while (true)
{
    Console.WriteLine("****************************************************");
    Console.Write("Market sistemine hoş geldin. Lütfen işleminizi seçin. \n1- Ürünleri Fiyatlarıyla beraber listele \n2- Ürün ara \n3- Çıkış \nSeciminiz: ");
    int secim = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine(" ");

    string[,] urunler = new string[3, 3]
            {
    {"elma","karpuz","fındık"},
    {"armut","kavuz","ceviz"},
    {"çikolata","cips","kola"}
            };

    int[,] fiyatlar = new int[3, 3]
            {
    {10,20,30},
    {15,25,35},
    {5,40,45}
            };

    switch (secim)
    {
        case 1:

            for (int i = 0; i < 3; i++)
            {
                for (int k = 0; k < 3; k++)
                {
                    Console.WriteLine($"Ürün: {urunler[i, k]} \nFiyatı: {fiyatlar[i, k]}\n");
                }
            }
            break;


        case 2:

            Console.Write("Aramak istediğiniz ürünü yazın: ");
            string aranan = Console.ReadLine().ToLower();
            bool bulundu = false;

            for (int i = 0; i < 3; i++)
            {
                for (int k = 0; k < 3; k++)
                {
                    if (urunler[i, k].ToLower() == aranan)
                    { 
                        Console.WriteLine($"Ürün bulundu: {urunler[i, k]} - {fiyatlar[i, k]} TL");
                        bulundu = true;
                        break;
                    }
                }
            }

            if (!bulundu)
                Console.WriteLine("Ürün bulunamadı.");
            break;

        case 3:
            Console.WriteLine("Programdan çıkıyorsunuz.");
            return;

        default:
            break;
    }
}