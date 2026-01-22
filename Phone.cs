using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homework14;

internal class Phone
{
    public string Name { get; set; }
    public string Producer { get; set; }
    public int Price { get; set; }
    public DateTime ReleaseDate { get; set; }
    
    public Phone(string name, string producer, int price, DateTime date)
    {
        Name = name;
        Producer = producer;
        Price = price;
        ReleaseDate = date;
    }

    public override string ToString()
    {
        return $"{Name} - {Producer}, {Price} $, release date: {ReleaseDate.ToString()}";
    }

}
