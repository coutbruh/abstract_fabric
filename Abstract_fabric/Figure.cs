using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Abstract_fabric
{
    public abstract class Figure
    {
        public System.Windows.Media.Color Color { get; set; }
        public abstract UIElement CreateUIElement(double size = 50);
    }
}
