using System.ComponentModel.DataAnnotations;

namespace Core.Enums
{
    public enum SubjectType
    {

        [Display(Name = "Toán học")]
        Mathematics,

        [Display(Name = "Vật lý")]
        Physics,

        [Display(Name = "Hóa học")]
        Chemistry,

        [Display(Name = "Sinh học")]
        Biology,

        [Display(Name = "Anh văn")]
        English,

        [Display(Name = "Văn học")]
        Vietnamese,

        [Display(Name = "Lịch sử")]
        History,

        [Display(Name = "Địa lý")]
        Geography
    }
}
