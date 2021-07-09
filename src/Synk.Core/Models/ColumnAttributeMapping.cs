using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CL.ActiveEngine.Core.Models
{
    /// <summary>
    /// Table That contain the Columns and it's matched attribute from Active Directory
    /// </summary>
    public class ColumnAttributeMapping
    {
        /// <summary>
        /// Auto ID
        /// </summary>
        [Key]
        public int MappingID { get; set; }
        /// <summary>
        /// Unique name of each iteam
        /// </summary>
        public string ItemName { get; set; }
        /// <summary>
        /// Table Column Name
        /// </summary>
        public string ColumnName { get; set; }
        /// <summary>
        /// AD attribute name
        /// </summary>
        public string AttributeName { get; set; }
        public string Prefix { get; set; }
        public string PostFix { get; set; }
        public bool DynamicType { get; set; }
        public int? MinLength { get; set; }
        public bool TitleCase { get; set; }
        #region ForeignKey
        [ForeignKey("SyncDriver")]
        public int SyncDriverID { get; set; }
        public SyncDriver SyncDriver { get; set; }
        #endregion
    }
}
