//برنامه ای که یک کارفرما میخواهد حقوق کارگران را محاسبه کند و به ازای هر ساغت 20 دلار حقوق میدهد 
//و اگر حقوق کل بالاتر از 800 دلار شد باید ده درصد مالیات بدهند
Console.Write("Saat kari:");
var Saat = double.Parse(Console.ReadLine() ?? "0");
var hoghogh = Saat * 20;
if (hoghogh > 800)
{
    hoghogh = hoghogh-(hoghogh-800)*0.1;
}
Console.Write($" hoghogh is {hoghogh}");

