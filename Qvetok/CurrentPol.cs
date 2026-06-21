using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Qvetok
{
    internal class CurrentPol
    {
        public static int IDP { get; set; }
        public static string Lodin { get; set; }

    }



    public static class ShoppingCart
    {
        public static Qvet1Entities GetNewContext()
        {
            return new Qvet1Entities();
        }

        public static void AddItem(int IDT, int K = 1)
        {
            using (var db = GetNewContext())
            {
                var ex = db.Cart
                    .FirstOrDefault(c => c.IDP == CurrentPol.IDP && c.IDT == IDT);
                if (ex != null)
                    ex.K += K;
                else
                {
                    db.Cart.Add(new Cart
                    {
                        IDP = CurrentPol.IDP,
                        IDT = IDT,
                        K = K
                    });
                }
                db.SaveChanges();
            }
        }
    }
}

