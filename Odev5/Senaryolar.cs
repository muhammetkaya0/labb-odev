namespace Odev5;

interface ISenaryo
{
    string Ad { get; }
    void Calistir(CihazYoneticisi yonetici);
}

class EvdenCikisSenaryosu : ISenaryo
{
    public string Ad => "Evden Çıkış";

    public void Calistir(CihazYoneticisi yonetici)
    {
        foreach (Cihaz cihaz in yonetici.Cihazlar)
        {
            if ((cihaz is Lamba or Klima) && cihaz.AcikMi)
                yonetici.CihazKapat(cihaz.Kimlik);
            else if (cihaz is GuvenlikSistemi && !cihaz.AcikMi)
                yonetici.CihazAc(cihaz.Kimlik);
        }
    }
}

class GeceSenaryosu : ISenaryo
{
    public string Ad => "Gece";

    public void Calistir(CihazYoneticisi yonetici)
    {
        foreach (Cihaz cihaz in yonetici.Cihazlar)
        {
            if (cihaz is Lamba lamba)
            {
                if (!lamba.AcikMi)
                    yonetici.CihazAc(lamba.Kimlik);

                if (lamba.Parlaklik != 20)
                    yonetici.CihazAyarla(lamba.Kimlik, 20);
            }
            else if (cihaz is Klima && cihaz.AcikMi)
                yonetici.CihazKapat(cihaz.Kimlik);
            else if (cihaz is GuvenlikSistemi && !cihaz.AcikMi)
                yonetici.CihazAc(cihaz.Kimlik);
        }
    }
}
