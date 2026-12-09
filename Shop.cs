using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Windows.Forms;
using System.Drawing;
using System.Collections.Generic;
using System.Linq;

internal static class Store
{
    const string Server = @"Server=(localdb)\MSSQLLocalDB;Integrated Security=true;Initial Catalog=";
    internal static DataTable Query(string sql, params object[] values)
    {
        using (var db = new SqlConnection(Server + "DogShopMN"))
        using (var cmd = Command(db, sql, values))
        using (var adapter = new SqlDataAdapter(cmd))
        {
            var result = new DataTable();
            adapter.Fill(result);
            return result;
        }
    }
    static SqlCommand Command(SqlConnection db, string sql, object[] values)
    {
        var cmd = new SqlCommand(sql, db);
        for (int i = 0; i < values.Length; i++) cmd.Parameters.AddWithValue("@p" + i, values[i]);
        return cmd;
    }
    internal static void Init()
    {
        using (var db = new SqlConnection(Server + "master"))
        using (var cmd = new SqlCommand("IF DB_ID('DogShopMN') IS NULL CREATE DATABASE DogShopMN", db))
        { db.Open(); cmd.ExecuteNonQuery(); }
        Query(@"SET XACT_ABORT ON; BEGIN TRAN;
IF OBJECT_ID('Accounts') IS NULL BEGIN
CREATE TABLE Accounts(Name nvarchar(60) PRIMARY KEY,Salt binary(16),Hash binary(32));
CREATE TABLE Products(Id int identity PRIMARY KEY,Category nvarchar(60),Name nvarchar(120),Price int CHECK(Price>0),Stock int CHECK(Stock>=0));
CREATE TABLE Sales(Id uniqueidentifier, Buyer nvarchar(60) REFERENCES Accounts(Name), SoldAt datetime2 DEFAULT SYSDATETIME(), ProductId int REFERENCES Products(Id), Price int, Qty int, PRIMARY KEY(Id,ProductId));
INSERT Products VALUES(N'Хоол',N'Хуурай хоол 1 кг',18000,50),(N'Хоол',N'Гөлөгний нойтон хоол',6500,40),(N'Хувцас',N'Өвлийн хүрэм · M',45000,12),(N'Хувцас',N'Борооны цув · S',32000,18),(N'Хэрэгсэл',N'Алхалтын оосор',22000,25),(N'Тоглоом',N'Резинэн бөмбөг',8500,30);
END;
INSERT Products(Category,Name,Price,Stock)
SELECT v.Category,v.Name,v.Price,v.Stock FROM (VALUES
(N'Хоол',N'Тахиатай хуурай хоол 2 кг',8500,20),
(N'Хоол',N'Үхрийн махтай хоол 3 кг',10000,21),
(N'Хоол',N'Загастай хоол 1 кг',11500,22),
(N'Хоол',N'Ахмад нохойн хоол 2 кг',13000,23),
(N'Хоол',N'Хургатай нойтон хоол',14500,24),
(N'Хоол',N'Цацагт хяруултай нухаш',16000,25),
(N'Хоол',N'Элэгтэй жигнэмэг',17500,26),
(N'Хоол',N'Шүд цэвэрлэх амттан',19000,27),
(N'Хоол',N'Хатаасан тахианы амттан',20500,28),
(N'Хоол',N'Гөлөгний хуурай хоол 2 кг',22000,29),
(N'Хувцас',N'Ноосон цамц · S',8500,20),
(N'Хувцас',N'Ноосон цамц · L',10000,21),
(N'Хувцас',N'Салхины куртик · M',11500,22),
(N'Хувцас',N'Зуны майк · S',13000,23),
(N'Хувцас',N'Дулаан хантааз · L',14500,24),
(N'Хувцас',N'Хүзүүний алчуур',16000,25),
(N'Хувцас',N'Улавчтай гутал · M',17500,26),
(N'Хувцас',N'Гэрэл ойлгогч хантааз · M',19000,27),
(N'Хэрэгсэл',N'Усны аяга',8500,20),
(N'Хэрэгсэл',N'Хоолны төмөр аяга',10000,21),
(N'Хэрэгсэл',N'Эвхдэг аяллын аяга',11500,22),
(N'Хэрэгсэл',N'Зөөлөн хүзүүвч · S',13000,23),
(N'Хэрэгсэл',N'Цээживч · M',14500,24),
(N'Хэрэгсэл',N'Сунадаг оосор',16000,25),
(N'Хэрэгсэл',N'Үсний сам',17500,26),
(N'Хэрэгсэл',N'Хумсны хайч',19000,27),
(N'Хэрэгсэл',N'Зөөлөн ор · L',20500,28),
(N'Хэрэгсэл',N'Зөөврийн цүнх',22000,29),
(N'Тоглоом',N'Олсон татлага',8500,20),
(N'Тоглоом',N'Дуугардаг нугас',10000,21),
(N'Тоглоом',N'Нисдэг таваг',11500,22),
(N'Тоглоом',N'Амттан нуудаг бөмбөг',13000,23),
(N'Тоглоом',N'Зөөлөн бамбарууш',14500,24),
(N'Тоглоом',N'Зажилдаг цагираг',16000,25)
) v(Category,Name,Price,Stock)
WHERE NOT EXISTS (SELECT 1 FROM Products WITH (UPDLOCK,HOLDLOCK) WHERE Name=v.Name);
IF OBJECT_ID('Deliveries') IS NULL CREATE TABLE Deliveries(Id uniqueidentifier PRIMARY KEY, Recipient nvarchar(100) NOT NULL, Phone nvarchar(24) NOT NULL, Address nvarchar(480) NOT NULL, Note nvarchar(300) NOT NULL);
IF OBJECT_ID('OrderProgress') IS NULL
CREATE TABLE OrderProgress(Id uniqueidentifier PRIMARY KEY, Stage tinyint NOT NULL CHECK(Stage BETWEEN 0 AND 3));
IF OBJECT_ID('CartVersions') IS NULL CREATE TABLE CartVersions(Buyer nvarchar(60) PRIMARY KEY, Revision bigint NOT NULL);
IF OBJECT_ID('SavedCart') IS NULL CREATE TABLE SavedCart(Buyer nvarchar(60),ProductId int REFERENCES Products(Id),Qty int NOT NULL CHECK(Qty>0),Price int NOT NULL,PRIMARY KEY(Buyer,ProductId));
IF OBJECT_ID('SavedAddresses') IS NULL CREATE TABLE SavedAddresses(Id int identity PRIMARY KEY,Buyer nvarchar(60),Recipient nvarchar(100),Phone nvarchar(24),Area nvarchar(160),Street nvarchar(300));
IF OBJECT_ID('CancelledOrders') IS NULL CREATE TABLE CancelledOrders(Id uniqueidentifier PRIMARY KEY);
COMMIT;");
    }
    internal static byte[] Hash(string password, byte[] salt)
    {
        using (var k = new Rfc2898DeriveBytes(password,salt,150000,HashAlgorithmName.SHA256)) return k.GetBytes(32);
    }
    static void ClaimCart(SqlConnection db, SqlTransaction tx,string buyer,long revision)
    {
        using(var cmd=Command(db,@"UPDATE CartVersions SET Revision=Revision+1 WHERE Buyer=@p0 AND Revision=@p1;
IF @@ROWCOUNT=0 THROW 50000,N'Сагс өөр цонхонд шинэчлэгдсэн байна. Дахин шалгана уу.',1;
DELETE SavedCart WHERE Buyer=@p0;",new object[]{buyer,revision}))
        {cmd.Transaction=tx; cmd.ExecuteNonQuery();}
    }
    internal static void SaveCart(string buyer,long revision,Dictionary<int,CartItem> cart)
    {
        using(var db=new SqlConnection(Server+"DogShopMN"))
        {
            db.Open();
            using(var tx=db.BeginTransaction())
            {
                ClaimCart(db,tx,buyer,revision);
                foreach(var p in cart)
                using(var cmd=Command(db,"INSERT SavedCart VALUES(@p0,@p1,@p2,@p3)",new object[]{buyer,p.Key,p.Value.Qty,p.Value.Price}))
                {cmd.Transaction=tx;cmd.ExecuteNonQuery();}
                tx.Commit();
            }
        }
    }
    internal static void Buy(string buyer, Dictionary<int,CartItem> cart, Checkout delivery,long revision)
    {
        using (var db = new SqlConnection(Server + "DogShopMN"))
        {
            db.Open();
            using (var tx = db.BeginTransaction())
            {
                ClaimCart(db,tx,buyer,revision);
                if(delivery.SaveAddress)
                using(var cmd=Command(db,@"IF NOT EXISTS(SELECT 1 FROM SavedAddresses WHERE Buyer=@p0 AND Recipient=@p1 AND Phone=@p2 AND Area=@p3 AND Street=@p4)
                    INSERT SavedAddresses(Buyer,Recipient,Phone,Area,Street) VALUES(@p0,@p1,@p2,@p3,@p4)",new object[]{buyer,delivery.Recipient,delivery.Phone,delivery.Area,delivery.Street}))
                {cmd.Transaction=tx;cmd.ExecuteNonQuery();}
                var receipt = Guid.NewGuid();
                using(var cmd=Command(db,"INSERT Deliveries(Id,Recipient,Phone,Address,Note) VALUES(@p0,@p1,@p2,@p3,@p4)",new object[]{receipt,delivery.Recipient,delivery.Phone,delivery.Address,delivery.Note}))
                { cmd.Transaction=tx; cmd.ExecuteNonQuery(); }
                foreach (var pair in cart.OrderBy(p => p.Key))
                using (var cmd = Command(db,@"UPDATE Products SET Stock=Stock-@p0 WHERE Id=@p1 AND Stock>=@p0 AND Price=@p2;
IF @@ROWCOUNT=0 THROW 50000,N'Барааны үлдэгдэл хүрэлцэхгүй эсвэл үнэ өөрчлөгдсөн байна.',1;
INSERT Sales(Id,Buyer,ProductId,Price,Qty) VALUES(@p3,@p4,@p1,@p2,@p0);",new object[]{pair.Value.Qty,pair.Key,pair.Value.Price,receipt,buyer}))
                { cmd.Transaction = tx; cmd.ExecuteNonQuery(); }
                tx.Commit();
            }
        }
    }
}
internal class CartItem { public string Name; public int Price; public int Qty; }

internal class Shop : Form
{
    string buyer;
    long revision;
    void RestoreCart()
    {
        var rows=Store.Query(@"SET XACT_ABORT ON; BEGIN TRAN;
IF NOT EXISTS(SELECT 1 FROM CartVersions WITH(UPDLOCK,HOLDLOCK) WHERE Buyer=@p0) INSERT CartVersions VALUES(@p0,0);
SELECT v.Revision,c.ProductId,p.Name,c.Price,c.Qty FROM CartVersions v LEFT JOIN SavedCart c ON c.Buyer=v.Buyer
LEFT JOIN Products p ON p.Id=c.ProductId WHERE v.Buyer=@p0; COMMIT;",buyer).Rows;
        cart.Clear();
        revision=(long)rows[0]["Revision"];
        foreach(DataRow r in rows) if(!r.IsNull("ProductId"))
            cart[(int)r["ProductId"]]=new CartItem{Name=(string)r["Name"],Price=(int)r["Price"],Qty=(int)r["Qty"]};
    }
    void PersistCart()
    {
        try {Store.SaveCart(buyer,revision,cart); revision++;}
        catch {RestoreCart(); ShowCart(); throw;}
        ShowCart();
    }
    readonly Dictionary<int,CartItem> cart = new Dictionary<int,CartItem>();
    static DataGridView Grid() => new DataGridView { Dock=DockStyle.Fill, ReadOnly=true, AllowUserToAddRows=false, MultiSelect=false, SelectionMode=DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible=false, BackgroundColor=Color.White };
    readonly DataGridView basket=Grid(), history=Grid();
    readonly Label total=new Label {AutoSize=true,Padding=new Padding(10)};
    static Button ActionButton(string title, Action run)
    {
        var b=new Button { Text=title, AutoSize=true, Height=36, FlatStyle=FlatStyle.Flat, BackColor=Color.FromArgb(29,82,67), ForeColor=Color.White, Padding=new Padding(10,3,10,3), Cursor=Cursors.Hand }; b.FlatAppearance.BorderSize=0;
        b.Click+=(s,e)=>{try { run(); } catch(Exception ex){ MessageBox.Show(ex.Message,"Дэлгүүр"); }};
        return b;
    }
    static Label Heading(string text,float size) => new Label {Text=text,AutoSize=true,MaximumSize=new Size(320,0),Font=new Font("Segoe UI",size,FontStyle.Bold),Margin=new Padding(4,4,4,12)};
    internal Shop()
    {
        Text="dog · Нохойн дэлгүүр"; Size=new Size(940,610); MinimumSize=new Size(670,450);
        StartPosition=FormStartPosition.CenterScreen; Font=new Font("Segoe UI",11);
        Login();
    }
    void Login()
    {
        Controls.Clear(); AcceptButton=null;
        var panel=new FlowLayoutPanel {Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,Padding=new Padding(36),WrapContents=false};
        Controls.Add(panel);
        panel.BackColor=Color.FromArgb(248,246,236);
        panel.Controls.Add(Heading("Тавтай морил",24));
        var brand=Heading("dog"+Environment.NewLine+"Нохойн дэлгүүр",30);
        brand.AutoSize=false; brand.Dock=DockStyle.Left; brand.Width=260;
        brand.TextAlign=ContentAlignment.MiddleCenter; brand.ForeColor=Color.White;
        brand.BackColor=Color.FromArgb(29,82,67); Controls.Add(brand);
        var name=new TextBox {Width=280,MaxLength=60};
        var pass=new TextBox {Width=280,UseSystemPasswordChar=true,MaxLength=256};
        panel.Controls.AddRange(new Control[]{new Label{Text="Хэрэглэгчийн нэр",AutoSize=true},name,new Label{Text="Нууц үг",AutoSize=true},pass});
        Action<bool> enter=register=>{
            var user=name.Text.Trim();
            if(user.Length==0 || pass.Text.Length==0) throw new Exception("Нэр, нууц үгээ оруулна уу.");
            if(register)
            {
                if(pass.Text.Length<8) throw new Exception("Нууц үг 8-аас доошгүй тэмдэгт байна.");
                var salt=new byte[16]; using(var rng=RandomNumberGenerator.Create()) rng.GetBytes(salt);
                try { Store.Query("INSERT Accounts VALUES(@p0,@p1,@p2)",user,salt,Store.Hash(pass.Text,salt)); }
                catch(SqlException ex) when(ex.Number==2627){throw new Exception("Энэ нэр бүртгэлтэй байна.");}
            }
            var rows=Store.Query("SELECT * FROM Accounts WHERE Name=@p0",user).Rows;
            if(rows.Count==0 || !Store.Hash(pass.Text,(byte[])rows[0]["Salt"]).SequenceEqual((byte[])rows[0]["Hash"])) throw new Exception("Нэр эсвэл нууц үг буруу байна.");
            buyer=(string)rows[0]["Name"]; pass.Clear(); RestoreCart(); MainView();
        };
        var login=ActionButton("Нэвтрэх",()=>enter(false));
        panel.Controls.Add(login); panel.Controls.Add(ActionButton("Шинээр бүртгүүлэх",()=>enter(true))); AcceptButton=login;
    }
    void MainView()
    {
        Controls.Clear(); AcceptButton=null;
        var tabs=new TabControl{Dock=DockStyle.Fill};
        Controls.Add(tabs);
        var shop=new TabPage("Бараа"); var bag=new TabPage("Миний сагс"); var orders=new TabPage("Миний захиалга");
        tabs.TabPages.AddRange(new[]{shop,bag,orders});
        var qty=new NumericUpDown{Minimum=1,Maximum=10000,Width=70};
        var search=new TextBox{Width=155};
        var catalog=new FlowLayoutPanel {Dock=DockStyle.Fill,AutoScroll=true,Padding=new Padding(12),BackColor=Color.FromArgb(244,243,235)};
        var bar=new FlowLayoutPanel {Dock=DockStyle.Top,AutoSize=true,Padding=new Padding(12),BackColor=Color.White};
        bar.Controls.AddRange(new Control[]{new Label{Text="Бараа хайх",AutoSize=true},search,new Label{Text="Тоо ширхэг",AutoSize=true},qty});
        var category=new ComboBox {DropDownStyle=ComboBoxStyle.DropDownList,Width=120};
        category.Items.Add("Бүх ангилал");
        foreach(DataRow row in Store.Query("SELECT DISTINCT Category FROM Products ORDER BY Category").Rows)
            category.Items.Add(row[0]);
        category.SelectedIndex=0;
        var size=new ComboBox {DropDownStyle=ComboBoxStyle.DropDownList,Width=110,Enabled=false};
        size.Items.AddRange(new[]{"Бүх хэмжээ","S","M","L"}); size.SelectedIndex=0;
        var sort=new ComboBox {DropDownStyle=ComboBoxStyle.DropDownList,Width=150};
        sort.Items.AddRange(new[]{"Ангиллаар","Үнэ өсөхөөр","Үнэ буурахаар"});
        sort.SelectedIndex=0;
        var min=new NumericUpDown {Maximum=int.MaxValue,ThousandsSeparator=true,Width=102};
        var max=new NumericUpDown {Maximum=int.MaxValue,ThousandsSeparator=true,Width=102};
        bar.Controls.AddRange(new Control[]{category,size,sort,new Label{Text="Доод үнэ ₮",AutoSize=true},min,new Label{Text="Дээд үнэ ₮ (0 = бүгд)",AutoSize=true},max});
        Action refresh=()=>{
            var rows=Store.Query("SELECT Id,Category,Name,Price,Stock FROM Products WHERE (LEN(@p0)=0 OR CHARINDEX(@p0,Name)>0 OR CHARINDEX(@p0,Category)>0) AND (@p1='' OR Category=@p1) AND (@p5='' OR RIGHT(Name,3)=N'· '+@p5) AND Price>=@p2 AND (@p3=0 OR Price<=@p3) ORDER BY CASE WHEN @p4=1 THEN Price END ASC, CASE WHEN @p4=2 THEN Price END DESC,Category,Id",search.Text.Trim(),category.SelectedIndex==0?"":category.Text,(int)min.Value,(int)max.Value,sort.SelectedIndex,size.Enabled && size.SelectedIndex>0?size.Text:"").Rows;
            catalog.SuspendLayout();
            while(catalog.Controls.Count>0) catalog.Controls[0].Dispose();
            foreach(DataRow row in rows)
            {
                int id=(int)row["Id"], price=(int)row["Price"], stock=(int)row["Stock"];
                string title=(string)row["Name"];
                var card=new FlowLayoutPanel {Width=245,AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,MinimumSize=new Size(245,0),BackColor=Color.White,Padding=new Padding(14),Margin=new Padding(7),FlowDirection=FlowDirection.TopDown,WrapContents=false};
                ProductDetail detail;
                if(ProductDetail.Items.TryGetValue(title,out detail))
                {
                    var photo=new PictureBox {Width=211,Height=145,SizeMode=PictureBoxSizeMode.Zoom,AccessibleName=title};
                    photo.Image=Image.FromFile(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Images",detail.File));
                    photo.Disposed+=(sender,args)=>photo.Image.Dispose();
                    card.Controls.Add(photo);
                }
                card.Controls.Add(new Label {Text=(string)row["Category"],ForeColor=Color.DarkOliveGreen,AutoSize=true});
                card.Controls.Add(new Label {Text=title,Width=211,Height=49,Font=new Font("Segoe UI",13,FontStyle.Bold)});
                if(detail!=null) card.Controls.Add(new Label {Text=detail.Description,Width=211,Height=65,ForeColor=Color.DimGray});
                card.Controls.Add(new Label {Text=price.ToString("N0")+" ₮",AutoSize=true});
                card.Controls.Add(new Label {Text="Үлдэгдэл "+stock,AutoSize=true,ForeColor=Color.DimGray});
                var add=ActionButton("Сагсанд нэмэх",()=>{
                    CartItem item;
                    if(!cart.TryGetValue(id,out item)) item=new CartItem{Name=title,Price=price};
                    if(item.Qty+(int)qty.Value>stock) throw new Exception("Үлдэгдэл хүрэлцэхгүй байна.");
                    item.Qty+=(int)qty.Value; cart[id]=item; PersistCart();
                    bag.Text="Миний сагс ("+cart.Values.Sum(x=>x.Qty)+")";
                });
                add.Enabled=stock>0; card.Controls.Add(add); catalog.Controls.Add(card);
            }
            if(rows.Count==0) catalog.Controls.Add(new Label{Text="Бараа олдсонгүй.",AutoSize=true});
            catalog.ResumeLayout();
        };
        category.SelectedIndexChanged+=(s,e)=>{size.Enabled=category.Text=="Хувцас"; refresh();};
        size.SelectedIndexChanged+=(s,e)=>refresh(); sort.SelectedIndexChanged+=(s,e)=>refresh();
        min.ValueChanged+=(s,e)=>refresh(); max.ValueChanged+=(s,e)=>refresh();
        search.TextChanged+=(s,e)=>refresh();
        shop.Controls.Add(catalog); shop.Controls.Add(bar);
        var actions=new FlowLayoutPanel{Dock=DockStyle.Bottom,AutoSize=true};
        Action<int> change=delta=>{
            if(basket.CurrentRow==null) return;
            int id=(int)basket.CurrentRow.Cells["Id"].Value;
            var item=cart[id];
            if(delta>0 && item.Qty>=Convert.ToInt32(Store.Query("SELECT Stock FROM Products WHERE Id=@p0",id).Rows[0][0]))
                throw new Exception("Үлдэгдэл хүрэлцэхгүй байна.");
            item.Qty+=delta;
            if(item.Qty==0) cart.Remove(id);
            PersistCart();
            foreach(DataGridViewRow row in basket.Rows)
                if((int)row.Cells["Id"].Value==id) basket.CurrentCell=row.Cells["Бараа"];
            bag.Text="Миний сагс ("+cart.Values.Sum(x=>x.Qty)+")";
        };
        actions.Controls.AddRange(new Control[]{ActionButton("−",()=>change(-1)),ActionButton("+",()=>change(1)),ActionButton("Сонгосныг хасах",()=>{
            if(basket.CurrentRow!=null) cart.Remove((int)basket.CurrentRow.Cells["Id"].Value); PersistCart(); bag.Text="Миний сагс ("+cart.Values.Sum(x=>x.Qty)+")";
        }),ActionButton("Захиалга хийх",()=>{
            if(cart.Count==0) throw new Exception("Сагс хоосон байна.");
            using(var delivery=new Checkout(buyer,cart.Values.Sum(x=>(long)x.Price*x.Qty)))
            {
                if(delivery.ShowDialog(this)!=DialogResult.OK) return;
                try {Store.Buy(buyer,cart,delivery,revision); revision++;}
                catch {RestoreCart(); ShowCart(); throw;}
            } cart.Clear(); bag.Text="Миний сагс"; ShowCart(); tabs.SelectedTab=orders; refresh();
        }),total});
        bag.Controls.Add(basket); bag.Controls.Add(actions); orders.Controls.Add(history); history.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.AllCells;
        Action loadOrders=()=>history.DataSource=Store.Query(@"SELECT s.Id [Захиалга],MIN(SoldAt) [Огноо],
            SUM(CAST(Qty AS bigint)) [Тоо],SUM(CAST(Qty AS bigint)*Price) [Нийт ₮],
            CASE WHEN COUNT(c.Id)>0 THEN N'Цуцлагдсан' ELSE CASE COALESCE(MAX(o.Stage),0) WHEN 0 THEN N'Хүлээн авсан' WHEN 1 THEN N'Бэлтгэж байна'
            WHEN 2 THEN N'Хүргэлтэд гарсан' WHEN 3 THEN N'Хүргэгдсэн' END END [Төлөв]
            FROM Sales s LEFT JOIN OrderProgress o ON o.Id=s.Id LEFT JOIN CancelledOrders c ON c.Id=s.Id WHERE Buyer=@p0 GROUP BY s.Id ORDER BY MIN(SoldAt) DESC",buyer);
        Action receipt=()=>{
            if(history.CurrentRow==null) return;
            var cells=history.CurrentRow.Cells;
            var id=(Guid)cells["Захиалга"].Value;
            var rows=Store.Query(@"SELECT p.Name,s.Qty,s.Price,d.Recipient,d.Phone,d.Address,d.Note
                FROM Sales s JOIN Products p ON p.Id=s.ProductId LEFT JOIN Deliveries d ON d.Id=s.Id
                WHERE s.Id=@p0 AND s.Buyer=@p1 ORDER BY p.Name",id,buyer).Rows;
            if(rows.Count==0)return;
            var text=new System.Text.StringBuilder();
            text.AppendLine("dog · Захиалгын баримт").AppendLine(id.ToString());
            text.AppendLine(cells["Огноо"].Value+"   ·   "+cells["Төлөв"].Value).AppendLine();
            foreach(DataRow r in rows)
                text.AppendLine(string.Format("{0}   ·   {1} × {2:N0} ₮ = {3:N0} ₮",r[0],r[1],r[2],(long)(int)r[1]*(int)r[2]));
            text.AppendLine().AppendLine(string.Format("Нийт: {0:N0} ₮",cells["Нийт ₮"].Value));
            var first=rows[0];
            if(!first.IsNull("Recipient")) text.AppendLine().AppendLine(first["Recipient"]+" · "+first["Phone"]).AppendLine(first["Address"].ToString()).AppendLine(first["Note"].ToString());
            using(var dialog=new Form {Text="Захиалгын баримт",Size=new Size(620,480),StartPosition=FormStartPosition.CenterParent})
            {
                dialog.Controls.Add(new TextBox {Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical,Dock=DockStyle.Fill,Font=Font,Text=text.ToString()});
                dialog.ShowDialog(this);
            }
        };
        var orderActions=new FlowLayoutPanel {Dock=DockStyle.Bottom,AutoSize=true};
        orderActions.Controls.Add(ActionButton("Баримт харах",receipt));
        orderActions.Controls.Add(ActionButton("Төлөв шинэчлэх",loadOrders));
        orderActions.Controls.Add(ActionButton("Дахин захиалах",()=>{
            if(history.CurrentRow==null)return;
            var id=(Guid)history.CurrentRow.Cells["Захиалга"].Value;
            RestoreCart(); ShowCart();
            var proposal=new Dictionary<int,CartItem>();
            var preview=new System.Text.StringBuilder();
            foreach(DataRow r in Store.Query(@"SELECT p.Id,p.Name,p.Stock,p.Price,s.Qty,s.Price OldPrice FROM Sales s JOIN Products p ON p.Id=s.ProductId WHERE s.Buyer=@p0 AND s.Id=@p1",buyer,id).Rows)
            {
                int key=(int)r["Id"],price=(int)r["Price"],wanted=(int)r["Qty"];
                cart.TryGetValue(key,out CartItem current);
                int existing=current==null?0:current.Qty;
                int add=Math.Min(wanted,Math.Max(0,(int)r["Stock"]-existing));
                preview.AppendLine(r["Name"]+" · "+add+"/"+wanted+" ш · "+price.ToString("N0")+" ₮");
                if(price!=(int)r["OldPrice"] || (current!=null && current.Price!=price)) preview.AppendLine("Үнэ шинэчлэгдсэн.");
                if(add<wanted) preview.AppendLine("Үлдэгдэл хүрэлцэхгүй.");
                if(add>0) proposal[key]=new CartItem{Name=(string)r["Name"],Price=price,Qty=existing+add};
            }
            if(proposal.Count==0){MessageBox.Show(this,preview.ToString(),"Нэмэх боломжгүй");return;}
            if(MessageBox.Show(this,preview.ToString(),"Сагсанд нэмэх үү?",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
            foreach(var p in proposal) cart[p.Key]=p.Value;
            PersistCart(); bag.Text="Миний сагс ("+cart.Values.Sum(x=>x.Qty)+")"; tabs.SelectedTab=bag;
        }));
        orderActions.Controls.Add(ActionButton("Захиалга цуцлах",()=>{
            if(history.CurrentRow==null)return;
            if(MessageBox.Show(this,"Сонгосон захиалгыг цуцлах уу?","Захиалга",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
            Store.Query(@"SET XACT_ABORT ON; BEGIN TRAN;
IF NOT EXISTS(SELECT 1 FROM Sales WHERE Id=@p0 AND Buyer=@p1) THROW 50000,N'Захиалга олдсонгүй.',1;
IF EXISTS(SELECT 1 FROM OrderProgress WITH(UPDLOCK,HOLDLOCK) WHERE Id=@p0 AND Stage>0)
OR EXISTS(SELECT 1 FROM CancelledOrders WITH(UPDLOCK,HOLDLOCK) WHERE Id=@p0)
THROW 50000,N'Зөвхөн хүлээн авсан захиалгыг цуцална.',1;
INSERT CancelledOrders VALUES(@p0);
UPDATE p SET Stock=Stock+s.Qty FROM Products p JOIN Sales s ON p.Id=s.ProductId WHERE s.Id=@p0 AND s.Buyer=@p1;
COMMIT;",history.CurrentRow.Cells["Захиалга"].Value,buyer);
            loadOrders(); refresh();
        }));
        orders.Controls.Add(orderActions);
        tabs.SelectedIndexChanged+=(s,e)=>{if(tabs.SelectedTab==orders)loadOrders();};
        var logout=ActionButton(buyer+" · Гарах",()=>{cart.Clear(); Login();});
        var header=new Panel {Dock=DockStyle.Top,Height=62,BackColor=Color.FromArgb(29,82,67),Padding=new Padding(18,8,18,8)};
        var logo=Heading("dog · Нохойн дэлгүүр",19); logo.ForeColor=Color.White; logo.Dock=DockStyle.Left;
        logout.Dock=DockStyle.Right; header.Controls.Add(logo); header.Controls.Add(logout); Controls.Add(header);
        bag.Text="Миний сагс ("+cart.Values.Sum(x=>x.Qty)+")"; refresh(); ShowCart();
    }
    void ShowCart()
    {
        basket.DataSource=cart.Select(p=>new {Id=p.Key,Бараа=p.Value.Name,Үнэ=p.Value.Price,Тоо=p.Value.Qty,Дүн=(long)p.Value.Qty*p.Value.Price}).ToList();
        total.Text="Нийт "+cart.Values.Sum(p=>(long)p.Qty*p.Price).ToString("N0")+" ₮";
    }
    [STAThread] static void Main()
    {
        Application.EnableVisualStyles();
        try { Store.Init(); Application.Run(new Shop()); }
        catch(Exception ex){MessageBox.Show(ex.Message,"dog");}
    }
}








