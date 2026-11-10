//Console.Write("Birinci ededi daxil edin:");
//int a = int.Parse(Console.ReadLine());
//Console.Write("Ikinci ededi daxil edin");
//int b = int.Parse(Console.ReadLine());
//int.cem = a + b;
//Console.WriteLine("Ededlerin cemi:" + cem);

//Console.Write("Duzbucaqlinin enini daxil edin:");
//int en = int.Parse(Console.ReadLine());
//Console.Write("Duzbucaqlinin uzunlugunu daxil edin:");
//int uzunluq = int.Parse(Console.ReadLine());
//int sahe = en * uzunluq;
//int perimetr = 2 * (en + uzunluq);
//Console.WriteLine("Duzbucaqlinin sahesi:" + sahe);
//Console.WriteLine("Duzbucaqlinin perimetri:" + perimetr);

//Console.WriteLine("Ucreqemli eded daxil edin:");
//int eded = int.Parse(Console.ReadLine());
//int teklik = eded % 10;
//int onluq = (eded / 10) % 10;
//int yuzluk = eded / 100;
//int cem = teklik + onluq + yuzluk;
//Console.WriteLine(" Reqemlerin cemi :" + cem);

//Console.WriteLine("Tersine cevirmek ucun ucreqemli eded daxil edin:");
//int eded = int.Parse(Console.ReadLine());
//int teklik = eded % 10;
//int onluq = (eded / 10) % 10;
//int yuzluk = eded / 100;
//int TersEded = teklik * 100 + onluq * 10 + yuzluk * 1;
//Console.WriteLine("Ededin tersi:" + TersEded);

//Console.WriteLine(" n ededi daxil edin:");
//int n = int.Parse(Console.ReadLine());
//if (n % 3 == 0 && n % 7 == 0)
//{
//    Console.WriteLine(n + "ededi hem 3-e, hem de 7-ye qaliqsiz bolunur.");
//}
//else
//{
//    Console.WriteLine(n + "ededi hem 3-e, hem de 7-ye eyni anda qaliqsiz bolunmur.");
//}

//Console.WriteLine("n ededi daxil edin:");
//int n = int.Parse(Console.ReadLine());
//Console.WriteLine(" m ededi daxil edin:");
//int m = int.Parse(Console.ReadLine());
//if (n % 2 == 0 && m % 2 == 0)
//{
//    int cem = n + m;
//    Console.WriteLine("Her iki eded cutdur.Cemi:" + cem);
//}
//else
//{
//    Console.WriteLine("Her iki eded cut deyil.");

// }

//Console.WriteLine("n ededi daxil edin:");
//int n = int.Parse(Console.ReadLine());
//Console.WriteLine(" m ededi daxile edin:");
//int m = int.Parse(Console.ReadLine());
//int say = 0;
//for (int i = n + 1; i < m; i++)
//{
//    if (i % 2 != 0)
//    {
//        say++;
//    }
//}
//    Console.WriteLine("Aradaki tek ededlerin sayi:" + say);

////Console.WriteLine("n ededi daxil edin:");
////int n = int.Parse(Console.ReadLine());
////if (n % 2 == 0 && n % 5 == 0)
////{
////    Console.WriteLine("n ededi hem 5-e, hem de 2-ye bolunur.");
////}
////else
////{
////    Console.WriteLine(" n ededi eyni anda hem 5-e, hem de 2-ye bolunmur.");
////}
////Console.ReadLine(); 
//Console.WriteLine(" n ededi daxil edin:");
//int n = int.Parse(Console.ReadLine());
//Console.WriteLine(" m ededi daxil edin:");
//int m = int.Parse(Console.ReadLine());
//if (n % 2 != 0 && m % 2 != 0)
//{
//     int hasil = n * m;
//    Console.WriteLine("Hasil:" + hasil);
//}
//else
//{
//    Console.WriteLine("Her iki eded tek deyil.");
//}
//Console.ReadLine();

//Console.WriteLine(" n ededi daxil edin:");
//int n = int.Parse(Console.ReadLine());
//Console.WriteLine(" m ededi daxile edin:");
//int m = int.Parse(Console.ReadLine());
//int cem = 0;
//    for ( int i= n + 1; i < m; i ++)
//{ 

//    if (i % 2 == 0)
//    {
//        cem = cem + i;
//    }

//}
//Console.WriteLine( "Aradaki cut ededlerin cemi:" + cem );
//Console.ReadLine();
//Console.WriteLine("Mehsulun qiymetini daxil edin:");
//double qiymet = Convert.ToDouble(Console.ReadLine());
//Console.WriteLine("Alicinin verdiyi pulu daxil edin:");
//double verilenPul = Convert.ToDouble(Console.ReadLine());
//if (verilenPul >= qiymet)
//{
//    double qaytarilacaqMebleg = verilenPul - qiymet;
//    Console.WriteLine("Pul kifayetdir. Qayterilacaq mebleg:" + qaytarilacaqMebleg + "AZN");
//}
//else
//{
//    double catismayanMebleg = qiymet - verilenPul;
//    Console.WriteLine("Pul kifayet etmir. Catismayan mebleg:" + catismayanMebleg + "AZN" );
//}
//Console.WriteLine("Yas daxil edin:");
//int yas= int.Parse(Console.ReadLine());
//if (yas < 12)
//{
//    Console.WriteLine("Bilet 5 manatdir.");
//}
//else
//{
//    Console.WriteLine("Bilet 8 manatdir.");
//}
//Console.ReadLine();

//Console.WriteLine("Bal daxil edin:");
//int bal =int.Parse(Console.ReadLine());
//if ( bal >= 51)
//{
//    Console.WriteLine("Kecdi.");
//}
//else
//{
//    Console.WriteLine("Kesildi.");
//}
//Console.ReadLine();

//Console.WriteLine("Sifaris meblegi daxil edin:");
//int mebleg= int.Parse(Console.ReadLine());
//if (mebleg >= 50)
//{
//    int yekunMebleg = mebleg;
//    Console.WriteLine("Yekun mebleg:" + yekunMebleg + "AZN");
//}
//else
//{
//    int yekunMebleg = mebleg + 5;
//    Console.WriteLine("Yekun mebleg:" + yekunMebleg + "AZN");
//}
//Console.ReadLine();

//Console.WriteLine("n ededi daxil edin:");
//int n= int.Parse(Console.ReadLine());
//if (n > 0)
//{
//    Console.WriteLine("n ededi musbet tam ededdir:");
//}
//else
//{ if (n == 0)
//    {
//        Console.WriteLine(" n ededi 0-dir.");
//    }
//    else
//    {
//        Console.WriteLine(" n ededi menfi tam ededdir.");
//     }
//}
//Console.ReadLine();

//Console.WriteLine("Musbet n tam ededi daxil edin:");
//int n = int.Parse(Console.ReadLine());  
//Console.WriteLine($"1-den {n}-e qeder tam ededler:");
//for (int i = 1; i <= n; i++)
//{
//    Console.Write(i + " ");
//}
//Console.ReadLine();

//Console.WriteLine("n tam ededi daxil edin:");
//int n= int.Parse(Console.ReadLine());
//int cem = 0;
//for (int i=1; i<=n;i++)
//{
//    cem = cem + i;
//}
//Console.WriteLine($"1-den {n}-e qeder olan ededlerin cemi:" + cem);
//Console.ReadLine();

//Console.WriteLine("n ededi daxil edin:");
//int n = int.Parse(Console.ReadLine());
//Console.WriteLine($"{n} ededinin vurma cedveli:");
//    for( int i=1; i <= 10; i++)
//    {
//    int hasil = n * i;
//    Console.WriteLine($"{n} * {i}={hasil}");
//    }
//    Console.ReadLine();

//int cem = 0;
//for(int i = 1; i<=7;i++)
//{
//Console.WriteLine($"{i}-ci gunde oxunan sehife sayi:");
//int sehifeSayi = int.Parse(Console.ReadLine());
//cem=cem + sehifeSayi;
//}
//Console.WriteLine("Bir heftede oxunan umumi sehife sayi:" + cem);
//Console.ReadLine();

//Console.WriteLine("Musbet n tam ededi daxil edin:");
//int n = int.Parse(Console.ReadLine());
//if (n > 0)
//{
//    for (int i = n; i > 0; i--) 
//    {
//        Console.Write(i + " ");
//    }
//}
//else
//{
//    Console.WriteLine("Musbet tam eded daxil et.");
//}
//Console.ReadLine();

//Console.WriteLine("Telebe sayini daxil et:");
//int telebeSayi= int.Parse(Console.ReadLine());
//int kecenTelebeSayi = 0;
//int kesilenTelebeSayi = 0;
//for (int i = 1; i <= telebeSayi; i++) 
//{
//    Console.WriteLine($"{i}-ci Telebenin balini daxil edin:");
//    int bal = int.Parse(Console.ReadLine());
//    if (bal >= 51)
//    {
//        Console.WriteLine("Kecdi.");
//        kecenTelebeSayi = kecenTelebeSayi + 1;
//    }
//    else
//    {
//        Console.WriteLine("Kesildi.");
//        kesilenTelebeSayi = kesilenTelebeSayi + 1;
//    }
//}
//Console.WriteLine("Imtahan hesabati.\n");
//Console.WriteLine("Umumi kesilen telebe sayi:" + kesilenTelebeSayi);
//Console.WriteLine("Umumi kecen telebe sayi:" + kecenTelebeSayi);

//Console.WriteLine("Daxil edeceyiniz edelerin sayini qeyd edin: ");
//int ededSayi=int.Parse(Console.ReadLine());
//int musbetEdedCem = 0;
//for (int i = 1; i <= ededSayi; i++)
//{
//    Console.WriteLine($"{i}-ci ededi daxil edin:");
//    int eded = int.Parse(Console.ReadLine());
//    if (eded > 0)
//    {
//        musbetEdedCem = musbetEdedCem + eded;
//     }
//}
//Console.WriteLine("Umumi musbet tam ededlerin cemi:" + musbetEdedCem);
//Console.ReadLine();

//Console.WriteLine("Musbet tame eded daxil edin:");
//int eded = int.Parse(Console.ReadLine());
//int tersEded = 0;
//    while (eded>0)
//    {
//    int qaliq = eded % 10;
//tersEded = (tersEded * 10) + qaliq;
//eded = eded / 10;
//    }
//    Console.WriteLine("Ededin tersi:" + tersEded);

//Console.WriteLine("Musbet n tam ededi daxil edin:");
//int n = int.Parse(Console.ReadLine());
//int birinci = 0;
//int ikinci = 1;
//Console.WriteLine("Fibonacci ardicilligi:");
//for( int i= 0; i <= n;i ++ )
//{
//    Console.Write(birinci + " ");
//    int novbeti = birinci + ikinci;
//    birinci = ikinci;
//    ikinci = novbeti;
//}
//Console.ReadLine();

//Console.WriteLine("Daxil ededceyiniz n eded sayini qeyd edin:");
//int n = int.Parse(Console.ReadLine());
//Console.WriteLine("Birinci ededi qeyd edin:");
//int enBoyukEded=int.Parse(Console.ReadLine());
//for (int i = 2; i <= n; i++)
//{
//    Console.WriteLine($"{i}-ci ededi daxil edin:");
//    int cariEded = int.Parse(Console.ReadLine());
//    if (cariEded > enBoyukEded)
//    {
//        enBoyukEded = cariEded;
//    }
//}
//Console.WriteLine("En boyuk eded:" + enBoyukEded);
//Console.ReadLine();

//int cem = 0;
//int ededSayi = 0;
//Console.WriteLine("Cem 100-u kecene qeder eded daxil edin.");
//while (true)
//{
//    Console.WriteLine("Musbet, tam eded daxil edin:");
//    int eded=int.Parse(Console.ReadLine());
//    if (eded > 0)
//    {
//        if (eded + cem < 100)
//        {
//            cem = cem + eded;
//            ededSayi = ededSayi + 1;
//        }
//        else
//        {
//            break;
//        }
//    }
//    else
//    {
//        Console.WriteLine("Musbet tam eded daxil et.");
//    }

//}
//Console.WriteLine("Cemi 100-u kecmeyen toplanan tam,musbet eded sayi:" + ededSayi);
//Console.WriteLine("100-den kicik yekun cem:" + cem);
//Console.ReadLine();

//string dogruSifre = "Code123";
//int cehdSayi = 0;
//Console.WriteLine("Sisteme giris ucun dogru sifreni daxil edin.");
//while(cehdSayi <3)
//{
//    Console.WriteLine("Sifre:");
//    string sifre = Console.ReadLine();
//    if (sifre == dogruSifre)
//    {
//        Console.WriteLine("Giris ugurludur.");
//        Console.ReadLine();
//        return;
//    }
//    else
//    {
//        Console.WriteLine("Tekrar cehd edin.");
//        cehdSayi = cehdSayi + 1;
//    }
//}
//Console.WriteLine("Giris bloklandi.");
//Console .ReadLine();







            
    


