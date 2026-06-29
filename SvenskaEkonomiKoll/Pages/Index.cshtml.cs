using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SvenskaEkonomiKoll.Pages
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        public double Lon { get; set; }

        [BindProperty]
        public double Hyra { get; set; }
        [BindProperty]

        public double Amortering { get; set; }
        [BindProperty]

        public double Mat { get; set; }

        [BindProperty]
        public double Transport { get; set; }

        [BindProperty]
        public double Ovrigt { get; set; }

        [BindProperty]
        public double Sparmal { get; set; }

        [BindProperty]
        public double Sakerhetspengar { get; set; }

        [BindProperty]
        public double KopPris { get; set; }

        public double TotalaUtgifter { get; set; }

        public double PengarKvar { get; set; }

        public double ManaderTillMal { get; set; }

        public double HyraProcent { get; set; }

        public double AmorteringsProcent { get; set; }

        public double MatProcent { get; set; }

        public double TransportProcent { get; set; }

        public double OvrigtProcent { get; set; }

        public string Status { get; set; } = "";

        public string Rekommendation { get; set; } = "";

        public bool VisaResultat { get; set; }

        public void OnGet()
        {
        }

        public void OnPost()
        {
            if(Lon <= 0)
            {
                Status = "❌ lön måste vara större en 0";
                VisaResultat = true;
                return;
            }

            TotalaUtgifter = Hyra + Mat + Transport + Ovrigt + Amortering;

            PengarKvar = Lon - TotalaUtgifter;

            if (PengarKvar > 0)
            {
                ManaderTillMal = Math.Round(Sparmal / PengarKvar, 1);
            }

            if (Lon > 0)
            {
                HyraProcent = Math.Round((Hyra / Lon) * 100, 1);
                MatProcent = Math.Round((Mat / Lon) * 100, 1);
                TransportProcent = Math.Round((Transport / Lon) * 100, 1);
                OvrigtProcent = Math.Round((Ovrigt / Lon) * 100, 1);
                AmorteringsProcent = Math.Round((Amortering / Lon) * 100, 1);
            }

            if (PengarKvar >= Lon * 0.3)
            {
                Status = "🟢 Bra ekonomi";
            }
            else if (PengarKvar > 0)
            {
                Status = "🟡 Okej ekonomi";
            }
            else
            {
                Status = "🔴 Risk";
            }

            double EfterKop = PengarKvar - KopPris;

            if (KopPris > 0)
            {                

                if (EfterKop >= Sakerhetspengar)
                {
                    Rekommendation = "✅ Köpet rekommenderas";
                }
                else
                {
                    Rekommendation = "❌ Köpet rekommenderas inte";
                }
            }
            else
            {
                Rekommendation = "";
            }

            VisaResultat = true;
        }
    }
}