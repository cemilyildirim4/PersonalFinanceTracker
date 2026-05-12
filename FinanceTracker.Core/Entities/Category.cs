using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FinanceTracker.Core.Entities.Enums;

namespace FinanceTracker.Core.Entities
{
    
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public TransactionType Type { get; set; }
        public string Description { get; set; }
    }
}