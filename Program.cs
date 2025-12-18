#region MyRegion
/*

İki boyutlu bir dizinin her satırının ve her sütununun toplamlarını ayrı ayrı hesaplayan ve bulduğu sonuçları ekranda görüntüleyen C# programı [for, array]
İki boyutlu iki diziyi toplayan C# programı [for, array]
String tipinde tanımlanmış dizideki elemanları yazdıran program [foreach, array]
10 elemanlı dizi içine kulanıcının 10tane şehir eklemesini sağlayan  Girilen baş harfe göre şehirleri listeleyen program [for, if, foreach, array]
Rastgele değerler ile doldurulan dizinin ortalamasını hesaplayan program [for, foreach, array]
C# String dizi içindeki en uzun kelimeyi bulan program [for, if, foreach, array]
Elemanları kullanıcı tarafından girilen 10 elemanlı string bir dizide, en uzun metni, en uzun metnin karakter sayısını ve en uzun metnin index numarasını bulan ve ekrana yazdıran program [for, if, array]
Elemanları kullanıcı tarafından dışarıdan girilen 10 elemanlı bir dizinin elemanlarını %10 arttıran ve ekrana yazdıran program [for, array]
Bilgisayarın girdiği rastgele sayılar ile diziyi dolduran program [for, random, array]
10 adet sayının tek ve çift olanlarını ayrı ayrı dizilere atan, dizilerin içinde kaç adet sayı oldugunu ve ortalamalarını gösteren program [for, if, else, ArrayList]

*/
#endregion


#region tersten yazdırma
//int[] dizi = { 2, 4, 6, 7, 8, 90, 123, 123, 1234, 65454, 32 };
//Array.Reverse(dizi);
//for (int i = 0; i < dizi.Length; i++)
//{

//    Console.WriteLine(dizi[i]);
//}
#endregion

#region 50 den küçük sayıların adedini bulma

//int[] dizi = { 1, 2, 3, 4, 4, 6, 8, 9, 654, 3, 45, 4, 23, 245, 23 };
//int quantıty = 0;
//for (int i = 0; i < dizi.Length; i++)
//    if (i < 50)
//    {
//        quantıty++;
//    }
//Console.WriteLine(quantıty);
//Console.ReadKey();
#endregion

#region 1 - 100 arasındaki sayılardan kullanıcının girdiği sayıya bölünen sayıları yazdıran program [for, if]

//Console.Write("Lütfen bölen sayıyı giriniz : ");
//int divizor = int.Parse(Console.ReadLine());
//for (int i = 0; i < 101; i++)
//{
//    if (i % divizor == 0)
//    {
//        Console.WriteLine(i); 
//    }
//}

#endregion

#region C# Console ekranında * sembolünden piramit çizdiren program [for, if, else]
/*
int diameter = int.Parse(Console.ReadLine());
Console.WriteLine(" ");
for (int i = 1; i <= diameter; i++)
{
    for (int k = diameter; k >= 0; k--)
    {
        Console.Write(" ");
       if(k== 0)
        {
            diameter--;
                }
 
    } 

    for (int j = 1; j <= i; j++)
    {
        Console.Write("*");
    } 
          
    Console.WriteLine();
}
Console.ReadKey();*/
#endregion

#region piramit 


//int kenarUzunlugu;
//string nesne;
//Console.Write("Uzunluk : ");
//kenarUzunlugu = Convert.ToInt32(Console.ReadLine());
//Console.Write("Ekrana yazılacak harf yada nesne: ");
//nesne = Console.ReadLine();
//int ortaNokta = kenarUzunlugu - 1;
//int taban = kenarUzunlugu * 2 - 1;
//for (int i = 0; i < kenarUzunlugu; i++)
//{
//    for (int k = 0; k < taban; k++)
//    {
//        if ((i + k == ortaNokta || k - i == ortaNokta))
//        {
//            Console.Write(nesne);
//        }
//        else if ((i + k >= ortaNokta && k - i <= ortaNokta))
//        {
//            Console.Write(nesne);
//        }
//        else if (i == ortaNokta)
//            Console.Write(nesne);
//        else
//            Console.Write(" ");

//    }
//    Console.WriteLine();
//}
//Console.ReadKey();
#endregion

#region Kullanıcı 0 girene kadar girdiği çift sayıların kaç tane olduğunu yazdıran program [while, if, else]

//int ciftSayiAdedi = 0;
//int girilenSayi;

//Console.WriteLine("Çıkış yapmak için '0' giriniz.");

//while (true)
//{
//    Console.Write("Bir sayı giriniz: ");

//    girilenSayi = int.Parse(Console.ReadLine());
//    if (girilenSayi == 0)
//    {
//        break;
//    }

//    if (girilenSayi % 2 == 0)
//    {
//        ciftSayiAdedi++;
//    }

//}

//Console.WriteLine("--------------------------------");
//Console.WriteLine("Toplam girilen çift sayı adedi: " + ciftSayiAdedi);

#endregion

#region Kullanıcı 0(sıfır) girene kadar kullanıncın girdiği sayıyı ekrana yazan program [while]

//Console.Write("lütfen sayılarınızı girin, eğer çıkmak istiyorsanız 0 basın :  ");

//while (true)
//{int input = int.Parse(Console.ReadLine());
//    if (input ==0)
//    {
//        break;
//    }
//        Console.WriteLine(input);
//}

#endregion

#region Kullanıcı negatif sayı girene kadar girdiği sayıların toplamını ekrana yazdıran program [while, if]

//int toplam = 1;
//int sayı =9;
//while (true)
//{
//    sayı = int.Parse(Console.ReadLine());

//    if (sayı > 0)
//    {

//        toplam *= sayı;
//    }
//    else
//    {
//        break;
//    }
//}

//Console.WriteLine("girdiğiniz sayıların çarpım {0} sayısına eşittir", toplam);

#endregion

#region C# Console ekranında while döngüsü ile devam etmek istediğimiz sürece toplama yapan program [while, if]

//int sayı;
//int toplam;
//sayı = 0;
//toplam = 0;
//Console.WriteLine("Lütfen toplamak isteğiniz sayıları giriniz : ");
//Console.WriteLine("----------------");
//while (true)
//{
//    sayı = int.Parse(Console.ReadLine());
//    toplam += sayı;
//    if (sayı == 0) { break; }

//}   Console.WriteLine($"girdiğiniz sayıların toplamı {toplam} olmalı");

#endregion

#region 0 ile 10 arasında rasgele seçilen sayıyı tahmin ettiren program [while, if, random]
//int rastgele_sayı, bizim_sayı;
//Random rastgele = new Random();
//rastgele_sayı = rastgele.Next(0, 11);
//Console.WriteLine("Lütfen birsayı tahmin ediniz ve tahmin ettiğiniz sayıyı giriniz : ");
//Console.WriteLine("------------------------------------------------------------");
//while (true)
//{

//    bizim_sayı = int.Parse(Console.ReadLine());
//    if (bizim_sayı == rastgele_sayı)
//    {
//        Console.WriteLine("Tebrikler doğru sayıyı tahmin ettiniz");
//    }
//    Console.WriteLine("Tüh bi daha dene");

//}

#endregion

#region 0 - 10 arasında rastgele girilen sayıyı kaç seferde tahmin ettiğini yazdıran program [while, if, else, random]

//int rastgele_sayı,deneme_sayısı=0, bizim_sayı;
//Random rastgele = new Random();
//rastgele_sayı = rastgele.Next(0, 11);
//Console.WriteLine("Lütfen birsayı tahmin ediniz ve tahmin ettiğiniz sayıyı giriniz : ");
//Console.WriteLine("------------------------------------------------------------");
//while (true)
//{
//    bizim_sayı = int.Parse(Console.ReadLine());
//    if (bizim_sayı != rastgele_sayı)
//    {
//        Console.WriteLine("Tüh bi daha dene");
//        deneme_sayısı++;
//    }
//    else
//    {
//        Console.WriteLine("Tebrikler doğru sayıyı tahmin ettiniz");
//        deneme_sayısı++;
//        Console.WriteLine($"{deneme_sayısı} defa denedin");
//    }
//}

#endregion

#region Klavyeden “0” girilmediği sürece girilen sayıları toplayan, sayı dışında her hangi bir değer girildiğinde de hatalı girdiniz uyarısı verip sayı istemeye devam eden program [while, try]



#endregion

#region Klavyeden girilen bir metnin içindeki sesli ve sessiz harflerin sayısını ekranda görüntüleyen program [for, if, array]


//string metin;
//Console.WriteLine("sen kelimeyi gir ben sana içindeki harfleri sayıyım");
//metin = Console.ReadLine();
//int maxHarf = metin.Length;
//char[] sesli = { 'a', 'e', 'u', 'ı', 'o', 'ü', 'i', 'ö' };
//int sesliHarfSayısı = 0, SessizHarfSayısı = 0;
//foreach (char harf in metin)
//{
//    foreach (char c in sesli)
//    {
//        if (harf == c)
//        {
//            sesliHarfSayısı++;
//        }
//    }
//}
//SessizHarfSayısı = maxHarf - sesliHarfSayısı;
//Console.WriteLine($"sesli harf sayısı {sesliHarfSayısı} tanedir");
//Console.WriteLine($"sessiz harf sayısı {SessizHarfSayısı} tanedir");

#endregion

#region calışma 1

//Console.Write("Lütfen bir isim giriniz: ");
//string isim = Console.ReadLine();

//int tekrarSayisi = 5; 

//for (int i = 0; i < isim.Length; i++)
//{
//    for (int t = 0; t < tekrarSayisi; t++)
//    {
//        int solBosluk = i;
//        int ortaBosluk = (isim.Length - i) * 2;

//        Console.Write(new string(' ', solBosluk) + isim[i]);

//        Console.Write(new string(' ', ortaBosluk) + isim[i]);

//        Console.Write(new string(' ', solBosluk));
//    }

//    Console.WriteLine();
//}

//Console.Read();
#endregion

#region zıkzaklı isim



//Console.Write("Lütfen bir isim giriniz : ");
//string isim = Console.ReadLine();

//// Başlangıç satırını hafızada tutuyoruz ki her seferinde buraya geri dönelim
//int baslangicSatiri = Console.CursorTop;

//// Yan yana kaç tane olacağını belirleyen döngü
//for (int i = 0; i < 5; i++)
//{
//    // Sizin değişkenleriniz (Her tekrarda sıfırlanmaları lazım)
//    int uzunluk = isim.Length;
//    int bosluk = 0;

//    // Her yeni isim için X koordinatını (yatay konumu) sağa kaydırıyoruz.
//    // (isim.Length * 3) diyerek harfler birbirine girmesin diye genişlik bırakıyoruz.
//    int solKenarBoslugu = i * (isim.Length * 3 - 2);

//    foreach (char harf in isim)
//    {
//        // KİLİT NOKTA: İmleci doğru konuma taşıyoruz
//        // X: solKenarBoslugu, Y: baslangicSatiri + o anki satır sayısı (bosluk)
//        Console.SetCursorPosition(solKenarBoslugu, baslangicSatiri + bosluk);

//        // --- Sizin Orijinal Kodunuz (Sadece WriteLine yerine Write kullandık) ---
//        Console.Write(new string(' ', bosluk) + harf);
//        Console.Write(new string(' ', uzunluk * 2) + harf);
//        // ---------------------------------------------------------------------

//        uzunluk--;
//        bosluk++;
//    }
//}

//// İşlem bitince imleci en alta atıyoruz ki "Press any key" yazısı şeklin üstüne binmesin.
//Console.SetCursorPosition(0, baslangicSatiri + isim.Length + 1);
//Console.Read();
#endregion

#region Klavyeden girilen bir metnin içindeki sesli harflerin yüzde oranlarını veren  [for, if, array]

//char[] sesli_harfler = { 'e', 'u', 'ı', 'o', 'ü', 'i', 'a', 'ö' };
//int sesli_sayaç = 0, sessiz_Sayaç = 0;
//Console.WriteLine("lütfen girmek istediğiniz metni belirtin               ");
//string kullanıcı_Girişi = Console.ReadLine();
//double metin_Uzunlıgu = kullanıcı_Girişi.Length;
//foreach (char harf in kullanıcı_Girişi)
//{
//    bool sesliMİ = false;
//    foreach (char sesli_HARF in sesli_harfler)
//    {
//        if (harf == sesli_HARF)
//        {
//            sesliMİ = true;
//            break;
//        }
//    }
//    if (sesliMİ)
//    {
//        sesli_sayaç++;

//    }
//    else
//    {
//        sessiz_Sayaç++;
//    }



//}
//Console.WriteLine($"% {(sesli_sayaç / metin_Uzunlıgu) * 100}");

//Console.WriteLine(sessiz_Sayaç);

#endregion

#region Klavyeden girilen bir cümledeki kelimelerin uzunluklarını ekrana yaz [for, array]
string cümle = Console.ReadLine();
int ilkKelime = 0, uzunluk = cümle.Length;
int kelimeSayısı = 1;
foreach (char harf in cümle)
{
   
    ilkKelime++;
    Console.Write(harf);
    for (int i = 0; i < kelimeSayısı; i++)
    {
        if (harf == ' ')
        {
            kelimeSayısı++;
            Console.WriteLine($" kelimesi {ilkKelime - 1} kadar harf barındırır");
            ilkKelime=0; 
            break;
        }
    }
}


#endregion

