using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CsvMapper.Entities
{
    public class Field
    {
        public int Id { get; set; }
        public int MapId { get; set; }
        public string SourceName { get; set; }
        public string DestinationName { get; set; }
        public Map Map { get; set; }
    }
}
