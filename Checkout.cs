using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

internal sealed class Checkout : Form
{
    readonly TextBox recipient = Input(100), phone = Input(24), area = Input(160),
        address = Input(300), note = Input(300);
    internal string Recipient => recipient.Text.Trim();
    internal string Phone => phone.Text.Trim();
    internal string Address => area.Text.Trim() + ", " + address.Text.Trim();
    internal string Note => note.Text.Trim();
    static TextBox Input(int limit) => new TextBox { MaxLength=limit, Dock=DockStyle.Top };
    internal Checkout(long amount)
    {
        Text="Хүргэлтийн захиалга"; StartPosition=FormStartPosition.CenterParent;
        Font=new Font("Segoe UI",11); ClientSize=new Size(530,520);
        MinimumSize=new Size(420,420);
        var form=new TableLayoutPanel { Dock=DockStyle.Fill,Padding=new Padding(20),ColumnCount=1,AutoScroll=true };
        Controls.Add(form);
        Field(form,"Хүлээн авагчийн нэр",recipient);
        Field(form,"Утасны дугаар",phone);
        Field(form,"Хот / аймаг, дүүрэг / сум",area);
        Field(form,"Хороо / баг, гудамж, байр, тоот",address);
        Field(form,"Хүргэлтийн нэмэлт заавар (заавал биш)",note);
        form.Controls.Add(new Label {Text="Барааны нийт үнэ: "+amount.ToString("N0")+" ₮",AutoSize=true});
        var buttons=new FlowLayoutPanel {AutoSize=true,Dock=DockStyle.Fill};
        var submit=new Button { Text="Захиалга батлах",AutoSize=true,BackColor=Color.FromArgb(29,82,67),ForeColor=Color.White };
        var cancel=new Button {Text="Буцах",AutoSize=true,DialogResult=DialogResult.Cancel};
        buttons.Controls.AddRange(new Control[]{submit,cancel}); form.Controls.Add(buttons);
        AcceptButton=submit; CancelButton=cancel;
        submit.Click+=(s,e)=>{
            foreach(var box in new[]{recipient,phone,area,address})
                if(string.IsNullOrWhiteSpace(box.Text)){box.Focus(); MessageBox.Show(this,"Нэмэлт заавраас бусад талбарыг бөглөнө үү."); return;}
            if(!Regex.IsMatch(Regex.Replace(Phone,@"[\s-]",""),@"^(?:\+976)?[0-9]{8}$"))
            {phone.Focus(); MessageBox.Show(this,"Утасны 8 оронтой дугаарыг оруулна уу. +976 угтвар ашиглаж болно."); return;}
            DialogResult=DialogResult.OK;
        };
    }
    static void Field(TableLayoutPanel form,string label,Control input)
    {
        form.Controls.Add(new Label {Text=label,AutoSize=true,Margin=new Padding(3,7,3,2)});
        form.Controls.Add(input);
    }
}
