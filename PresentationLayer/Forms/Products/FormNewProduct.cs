using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PresentationLayer.Forms.Products
{
    public partial class FormNewProduct : System.Windows.Forms.Form
    {
        public static EPermissions CurrentUser;
        public static EProducts DataProducts;
        public FormNewProduct(EPermissions Users, EProducts Product)
        {
            CurrentUser = Users;
            DataProducts = Product;
            InitializeComponent();
        }
    }
}
