using System.Collections.Generic;
internal sealed class ProductDetail
{
    internal readonly string File, Description;
    ProductDetail(string file, string description) { File=file; Description=description; }
    internal static readonly Dictionary<string,ProductDetail> Items=new Dictionary<string,ProductDetail>
    {
        {"Хуурай хоол 1 кг", new ProductDetail("item01.jpg", "Өдөр тутмын хооллолтод зориулсан 1 кг савлагаатай хуурай хоол.")},
        {"Гөлөгний нойтон хоол", new ProductDetail("item02.jpg", "Гөлөгт зориулсан, зөөлөн бүтэцтэй нойтон хоол.")},
        {"Өвлийн хүрэм · M", new ProductDetail("item03.jpg", "Хүйтэн өдөр өмсгөх M хэмжээтэй хүрэм.")},
        {"Борооны цув · S", new ProductDetail("item04.jpg", "Бороотой үед салхилуулахад зориулсан S хэмжээтэй цув.")},
        {"Алхалтын оосор", new ProductDetail("item05.jpg", "Алхалтын үед хүзүүвч эсвэл цээживчинд бэхлэх оосор.")},
        {"Резинэн бөмбөг", new ProductDetail("item06.jpg", "Шидэж авчруулах тоглоомд зориулсан резинэн бөмбөг.")},
        {"Тахиатай хуурай хоол 2 кг", new ProductDetail("item07.jpg", "Тахиатай хуурай хоол. Савлагааны жин 2 кг.")},
        {"Үхрийн махтай хоол 3 кг", new ProductDetail("item08.jpg", "Үхрийн махтай хуурай хоол. Савлагааны жин 3 кг.")},
        {"Загастай хоол 1 кг", new ProductDetail("item09.jpg", "Загастай хуурай хоол. Савлагааны жин 1 кг.")},
        {"Ахмад нохойн хоол 2 кг", new ProductDetail("item10.jpg", "Ахмад насны нохойд зориулсан 2 кг савлагаатай хоол.")},
        {"Хургатай нойтон хоол", new ProductDetail("item11.jpg", "Хурганы махтай нойтон хоол.")},
        {"Цацагт хяруултай нухаш", new ProductDetail("item12.jpg", "Цацагт хяруулын махтай зөөлөн нухаш.")},
        {"Элэгтэй жигнэмэг", new ProductDetail("item13.jpg", "Сургалтын үеэр урамшуулж өгөх элэгтэй жигнэмэг.")},
        {"Шүд цэвэрлэх амттан", new ProductDetail("item14.jpg", "Мэрж зажлах зориулалттай амттан.")},
        {"Хатаасан тахианы амттан", new ProductDetail("item15.jpg", "Хатаасан тахианы махан амттан.")},
        {"Гөлөгний хуурай хоол 2 кг", new ProductDetail("item16.jpg", "Гөлөгт зориулсан хуурай хоол. Савлагааны жин 2 кг.")},
        {"Ноосон цамц · S", new ProductDetail("item17.jpg", "Сэрүүн өдөр өмсгөх S хэмжээтэй ноосон цамц.")},
        {"Ноосон цамц · L", new ProductDetail("item18.jpg", "Том биетэй нохойд тааруулж сонгох L хэмжээтэй ноосон цамц.")},
        {"Салхины куртик · M", new ProductDetail("item19.jpg", "Салхитай өдрийн алхалтад зориулсан M хэмжээтэй куртик.")},
        {"Зуны майк · S", new ProductDetail("item20.jpg", "Дулааны улиралд өмсгөх S хэмжээтэй ханцуйгүй майк.")},
        {"Дулаан хантааз · L", new ProductDetail("item21.jpg", "Сэрүүн өдөр өмсгөх L хэмжээтэй хантааз.")},
        {"Хүзүүний алчуур", new ProductDetail("item22.jpg", "Хүзүүнд нь уяж зүүх гоёлын алчуур.")},
        {"Улавчтай гутал · M", new ProductDetail("item23.jpg", "Алхалтын үед сарвуунд өмсгөх M хэмжээтэй гутал.")},
        {"Гэрэл ойлгогч хантааз · M", new ProductDetail("item24.jpg", "Гэрэл тусахад тодорч харагдах M хэмжээтэй хантааз.")},
        {"Усны аяга", new ProductDetail("item25.jpg", "Ундны усыг нь хийж тавих аяга.")},
        {"Хоолны төмөр аяга", new ProductDetail("item26.jpg", "Хуурай болон нойтон хоол хийх төмөр аяга.")},
        {"Эвхдэг аяллын аяга", new ProductDetail("item27.jpg", "Аялал дуусахад эвхэж хураах зөөврийн аяга.")},
        {"Зөөлөн хүзүүвч · S", new ProductDetail("item28.jpg", "Жижиг нохойд тааруулж сонгох S хэмжээтэй хүзүүвч.")},
        {"Цээживч · M", new ProductDetail("item29.jpg", "Оосрыг нуруу талаас бэхлэх M хэмжээтэй цээживч.")},
        {"Сунадаг оосор", new ProductDetail("item30.jpg", "Алхах үед оосрын уртыг өөрчлөх боломжтой загвар.")},
        {"Үсний сам", new ProductDetail("item31.jpg", "Нохойн үсийг самнаж арчлах бариултай сам.")},
        {"Хумсны хайч", new ProductDetail("item32.jpg", "Нохойн хумс богиносгох зориулалттай хайч.")},
        {"Зөөлөн ор · L", new ProductDetail("item33.jpg", "Нохой тухлан хэвтэх L хэмжээтэй зөөлөн ор.")},
        {"Зөөврийн цүнх", new ProductDetail("item34.jpg", "Нохойг аялал, үзлэгт авч явах зориулалттай цүнх.")},
        {"Олсон татлага", new ProductDetail("item35.jpg", "Хамтдаа таталцаж тоглох сүлжмэл олсон тоглоом.")},
        {"Дуугардаг нугас", new ProductDetail("item36.jpg", "Дарахад дуугардаг нугасан хэлбэртэй тоглоом.")},
        {"Нисдэг таваг", new ProductDetail("item37.jpg", "Гадаа шидэж авчруулах зориулалттай таваг.")},
        {"Амттан нуудаг бөмбөг", new ProductDetail("item38.jpg", "Амттан хийж, өнхрүүлэн тоглуулдаг бөмбөг.")},
        {"Зөөлөн бамбарууш", new ProductDetail("item39.jpg", "Тэвэрч, зөөж тоглох бамбарууш хэлбэртэй тоглоом.")},
        {"Зажилдаг цагираг", new ProductDetail("item40.jpg", "Мэрж тоглох зориулалттай цагираг хэлбэрийн тоглоом.")},
    };
}
