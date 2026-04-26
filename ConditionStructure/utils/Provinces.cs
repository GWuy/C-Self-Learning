namespace ConditionStructure.utils
{
    public class Provinces
    {
        public string GetProvinces(string provinceCode)
        {
            if (string.IsNullOrEmpty(provinceCode)) return "Không xác định";

            return provinceCode.ToLower() switch
            {
                "t" => "Quận 1",
                "s" => "Bình Thạnh",
                "x" => "Thủ Đức",
                "v" => "Gò Vấp",
                "p" => "Tân Bình",
                "u" => "Phú Nhuận",
                "r" => "Quận 3",
                "d" => "Quận 4",
                "b" => "Quận 5",
                "k" => "Quận 10",
                "l" => "Tân Phú",
                "h" => "Hóc Môn",
                _ => "Không xác định"
            };
        }
    }
}