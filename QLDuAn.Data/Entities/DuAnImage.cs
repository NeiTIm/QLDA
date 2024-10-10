using QLDuAnSolution.Data.Entities;

public class DuAnImage
{
    public int IdImage { get; set; }  // Sửa lỗi chính tả ở đây

    public string ImagePath { get; set; }

    public int IdDuAn { get; set; }

    // Thuộc tính điều hướng
    public DuAn DuAn { get; set; }
}
    