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

namespace PresentationLayer.Forms.Brands
{
    public partial class FormBrands : System.Windows.Forms.Form
    {
        public static EPermissions CurrentUser;
        public FormBrands(EPermissions Users)
        {
            CurrentUser = Users;
            InitializeComponent();
        }
    }
}
