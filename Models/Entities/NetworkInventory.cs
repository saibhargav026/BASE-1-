using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DIT_DIARY_PORTAL.Models.Entities
{
    [Table("NETWORK_INVENTORY")]
    public class NetworkInventory
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SNO { get; set; } // NUMBER NOT NULL
        public string? BRANCH_NAME { get; set; }
        public string? SOL_ID { get; set; }
        public string? IBR_CODE { get; set; }
        public string? BRANCH_CATEGORY { get; set; }
        public string? RO_NAME { get; set; }
        public string? RO_CODE { get; set; }
        public string? ZONE_NAME { get; set; }
        public string? ZO_CODE { get; set; }
        public string? STATE { get; set; }
        public string? ADDRESS { get; set; }
        public string? PIN_CODE { get; set; }
        public string? LAN_IP_ADDRESS_VLAN_100 { get; set; }
        public string? PRIMARY_LINK { get; set; }
        public string? PRIMARY_BANDWIDTH { get; set; }
        public string? PRIMARY_LINK_TYPE_MPLS_LL_4G_VSAT { get; set; } // Matched to SQL
        public string? PRIMARY_LINK_ANNUAL_CHARGES { get; set; }
        public string? PRIMARY_WAN_IP { get; set; }
        public string? SECONDARY_LINK_AVAILABLE { get; set; }
        public string? SECONDARY_LINK { get; set; }
        public string? SECONDARY_BANDWIDTH { get; set; }
        public string? SECONDARY_LINK_TYPE { get; set; }
        public string? SECONDARY_LINK_ARC { get; set; }
        public string? SECONDARY_WAN_IP { get; set; }
        public string? BRANCH_EMAIL_ADDRESS { get; set; }
        public string? BRANCH_MOBILE_NUMBER { get; set; }
        public string? PRIMARY_LINK_CONNECTED_INTERACE { get; set; }
        public string? SECONDARY_LINK_CONNECTED_INTERFACE { get; set; }
    }
}