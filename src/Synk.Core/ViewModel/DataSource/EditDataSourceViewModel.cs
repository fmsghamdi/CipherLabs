using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.ViewModel.DataSource
{
    public   class EditDataSourceViewModel
    {
        public int DataSourceID { get; set; }
        [Required(ErrorMessage ="Set datasource name")]
        public string DataSourceName { get; set; }
        public string DataSourceDescription { get; set; }
    }
}
