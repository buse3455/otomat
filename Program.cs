using System.ComponentModel.Design;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int urunsayisi = 3;
            string[] urunler = new string[urunsayisi];

            urunler[0] = "Kola";
            urunler[1] = "Fanta";
            urunler[2] = "Sprite";

            int[] fiyat = new int[urunler.Length];
            fiyat[0] = 30;
            fiyat[1] = 50;
            fiyat[2] = 40;
            Console.WriteLine("yönetim için 1i ,alışveriş için 2 yi tuşlayınız ");
            int yonetimsecim = Convert.ToInt32(Console.ReadLine());

            if (yonetimsecim == 2)
            {
            TEKRAR1:
                Console.WriteLine("Aşağıdaki ürünlerimiz mevcuttur, istediğiniz ürünün adını doğru şekilde giriniz : ( yönetim için 5i tuşlayınız) ");
                for (int i = 0; i < urunsayisi; i++)
                {
                    Console.WriteLine(urunler[i] + " " + fiyat[i] + " " + "tl");

                }

                string secim = Console.ReadLine();

                Console.WriteLine("yatırılacak tutarı seçiniz : ");
                int para = Convert.ToInt32(Console.ReadLine());

                if (secim == urunler[0])
                {
                    if (para == fiyat[0])
                    {
                        Console.WriteLine("içeceğinizi alabilirsiniz");
                    }
                    else if (para < fiyat[0])
                    {
                    TEKRAR3:
                        Console.WriteLine("yetersiz bakiye . para ekle 1 , para iade 2");
                        int secim2 = Convert.ToInt32(Console.ReadLine());

                        if (secim2 == 1)
                        {
                            Console.WriteLine("eklenecek tutarı giriniz ");
                            int ekle = Convert.ToInt32(Console.ReadLine());
                            para += ekle;
                            if (para == fiyat[0])
                            {
                                Console.WriteLine("içeceğinizi alabilirsiniz");

                            }
                            else if (para < fiyat[0])
                            {
                                goto TEKRAR3;
                            }
                            else
                            {
                                Console.WriteLine("para üstü : " + (para - fiyat[0]) + " tl iade edilecektir. İçeceğinizi alabilirsiniz");
                            }
                        }
                        else
                        {
                            Console.WriteLine("paranız iade edilecektir , iyi günler");
                        }

                    }
                    else
                    {
                        Console.WriteLine("para üstü : " + (para - fiyat[0]) + " tl iade edilecektir. İçeceğinizi alabilirsiniz");
                    }
                }



                else if (secim == urunler[1])
                {
                    if (para == fiyat[1])
                    {
                        Console.WriteLine("içeceğinizi alabilirsiniz");
                    }
                    else if (para < fiyat[1])
                    {
                    TEKRAR5:
                        Console.WriteLine("yetersiz bakiye . para ekle 1 , para iade 2");
                        int secim2 = Convert.ToInt32(Console.ReadLine());

                        if (secim2 == 1)
                        {
                            Console.WriteLine("eklenecek tutarı giriniz ");
                            int ekle = Convert.ToInt32(Console.ReadLine());
                            para += ekle;
                            if (para == fiyat[1])
                            {
                                Console.WriteLine("içeceğinizi alabilirsiniz");

                            }
                            else if (para < fiyat[1])
                            {
                                goto TEKRAR5;
                            }
                            else
                            {
                                Console.WriteLine("para üstü : " + (para - fiyat[1]) + " tl iade edilecektir. İçeceğinizi alabilirsiniz");
                            }
                        }
                        else
                        {
                            Console.WriteLine("paranız iade edilecektir , iyi günler");
                        }

                    }
                    else
                    {
                        Console.WriteLine("para üstü : " + (para - fiyat[1]) + " tl iade edilecektir. İçeceğinizi alabilirsiniz");
                    }
                }



                else if (secim == urunler[2])
                {
                    if (para == fiyat[2])
                    {
                        Console.WriteLine("içeceğinizi alabilirsiniz");
                    }
                    else if (para < fiyat[2])
                    {
                    TEKRAR9:
                        Console.WriteLine("yetersiz bakiye . para ekle 1 , para iade 2");
                        int secim2 = Convert.ToInt32(Console.ReadLine());

                        if (secim2 == 1)
                        {
                            Console.WriteLine("eklenecek tutarı giriniz ");
                            int ekle = Convert.ToInt32(Console.ReadLine());
                            para += ekle;
                            if (para == fiyat[2])
                            {
                                Console.WriteLine("içeceğinizi alabilirsiniz");

                            }
                            else if (para < fiyat[2])
                            {
                                goto TEKRAR9;
                            }
                            else
                            {
                                Console.WriteLine("para üstü : " + (para - fiyat[2]) + " tl iade edilecektir. İçeceğinizi alabilirsiniz");
                            }
                        }
                        else
                        {
                            Console.WriteLine("paranız iade edilecektir , iyi günler");
                        }

                    }
                    else
                    {
                        Console.WriteLine("para üstü : " + (para - fiyat[2]) + " tl iade edilecektir. İçeceğinizi alabilirsiniz");
                    }
                }
                else if (secim != urunler[0] || secim != urunler[1] || secim != urunler[2])
                {
                    Console.WriteLine("hatalı ürün seçimi yaptınız,lütfen tekrar deneyiniz");
                    goto TEKRAR1;
                }
            }
           

        



            else if (yonetimsecim == 1)
            {
                int sifre = 1905;
                Console.WriteLine("şifre giriniz :");
                int girilensifre = Convert.ToInt32(Console.ReadLine());

                if (girilensifre == sifre)
                {
                    Console.WriteLine("yönetim paneline hoşgeldiniz.. ürün eklemek için 1, ürün fiyat değiştirmek için 2, ürün silmek için 3 e , ürünleri listelemek için 4 ü, günsonu toplam satış için 5i tuşlayınız :");
                    int yonetimsecim2 = Convert.ToInt32(Console.ReadLine());

                    if (yonetimsecim2 == 1)
                    {
                        Console.WriteLine("eklemek istediğiniz ürün adını giriniz : ");
                        string yeniurun = Console.ReadLine();
                        Console.WriteLine("eklemek istediğiniz ürün fiyatını giriniz : ");
                        int yenifiyat = Convert.ToInt32(Console.ReadLine());
                        Array.Resize(ref urunler, urunler.Length + 1);
                        Array.Resize(ref fiyat, fiyat.Length + 1);
                        urunler[urunler.Length - 1] = yeniurun;
                        fiyat[fiyat.Length - 1] = yenifiyat;
                        Console.WriteLine("ürün başarıyla eklenmiştir. Güncel ürün listesi : ");
                        for (int i = 0; i < urunler.Length; i++)
                        {
                            Console.WriteLine(urunler[i] + " " + fiyat[i] + " " + "tl");
                        }
                    }
                    else if (yonetimsecim2 == 2)
                    {
                        Console.WriteLine("fiyatını değiştirmek istediğiniz ürünün adını giriniz : ");
                        string urunad = Console.ReadLine();
                        for (int i = 0; i < urunler.Length; i++)
                        {
                            if (urunad == urunler[i])
                            {
                                Console.WriteLine("yeni fiyatı giriniz : ");
                                int yeniFiyat = Convert.ToInt32(Console.ReadLine());
                                fiyat[i] = yeniFiyat;
                                Console.WriteLine("fiyat başarıyla güncellenmiştir. Güncel ürün listesi : ");
                                for (int j = 0; j < urunler.Length; j++)
                                {
                                    Console.WriteLine(urunler[j] + " " + fiyat[j] + " " + "tl");

                                }
                            }
                        }

                    }

                    else if (yonetimsecim2 == 3)
                    {
                        Console.WriteLine("silmek istediğiniz ürünün adını giriniz : ");
                        string urunsil = Console.ReadLine();
                        for (int i = 0; i < urunler.Length; i++)
                        {
                            if (urunsil == urunler[i])
                            {
                                for (int j = i; j < urunler.Length - 1; j++)
                                {
                                    urunler[j] = urunler[j + 1];
                                    fiyat[j] = fiyat[j + 1];
                                }

                                Array.Resize(ref urunler, urunler.Length - 1);
                                Array.Resize(ref fiyat, fiyat.Length - 1);
                                Console.WriteLine("ürün silinmiştir güncel ürün listesi : ");
                                for (int k = 0; k < urunler.Length; k++)
                                {
                                    Console.WriteLine(urunler[k] + " " + fiyat[k] + " " + "tl");
                                }
                            }
                        }
                    }

                    else if (yonetimsecim2==4)
                    {
                        Console.WriteLine("güncel ürün listesi :");
                        for (int k = 0; k < urunler.Length; k++)
                        {
                            Console.WriteLine(urunler[k] + " " + fiyat[k] + " " + "tl");
                        }

                    }

                    else if (yonetimsecim2 == 5)
                    {
                        Console.WriteLine("gunsonu toplam satış raporu hazırlanıyor..");

                    }

                }

                else
                {
                    Console.WriteLine("hatalı  şifre girdiniz.. program sonlandırılıyor");

                }


            }

            }
    }
}
