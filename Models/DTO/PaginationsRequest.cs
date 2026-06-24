namespace DIT_DIARY_PORTAL.Models.DTO
{
    public class Response<T>
    {
        public string? status { get; set; }
        public string? Message { get; set; }
        public List<T>? Data { get; set; }
        public T? rData { get; set; }
    }

    public class PaginationsResponse<DataTableList>
    {
        public int TOTAL_COUNT { get; set; }
        public int PAGE_SIZE { get; set; }
        public int PAGE_NUMBER { get; set; }
        public string? TITLE { get; set; }
        public string? BRANCH_CODE { get; set; }
        public List<DataTableList> dataTables { get; set; }
    }  
}
