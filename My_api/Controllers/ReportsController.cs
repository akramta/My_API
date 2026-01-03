using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using My_api.Model;
using System.Data;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly string connectionString =
        @"Data Source=TECH-INFO\SQLEXPRESS;Initial Catalog=Station;Integrated Security=True;TrustServerCertificate=True";

    [HttpGet("weekly-boxes")]
    public IActionResult GetWeeklyBoxesReport()
    {
        try
        {
            var list = new List<ReportBoxDto>();

            using (Microsoft.Data.SqlClient.SqlConnection conn = new Microsoft.Data.SqlClient.SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
                    SELECT 
                        BoxID,
                        ISNULL(CONSUMPTION, 0) AS CONSUMPTION,
                        ISNULL(TOTAL_CONSUMPTION_FROM_READINGS, 0) AS TOTAL_CONSUMPTION_FROM_READINGS,
                        ISNULL(LOSE, 0) AS LOSE,
                        CASE WHEN TOTAL_CONSUMPTION_FROM_READINGS = 0 THEN 0
                             ELSE CAST(LOSE * 100.0 / TOTAL_CONSUMPTION_FROM_READINGS AS DECIMAL(10,2))
                        END AS LOSE_PERCENT,
                        ISNULL(TOTAL_ARREARS, 0) AS TOTAL_ARREARS,
                        ISNULL(TOTAL_Due, 0) AS TOTAL_DUE,
                        ISNULL(TOTAL_PAYMENTS, 0) AS TOTAL_PAYMENTS,
                        ISNULL(TOTAL_REMAINING, 0) AS TOTAL_REMAINING,
                        ISNULL(READING_VALUE, '') AS READING_VALUE
                    FROM Boxes
                    ORDER BY BoxID;
                ";

                using (Microsoft.Data.SqlClient.SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new ReportBoxDto
                        {
                            BoxId = reader.GetInt32(0),
                            Consumption = reader.GetDecimal(1),
                            TotalConsumptionFromReadings = reader.GetDecimal(2),
                            Lose = reader.GetDecimal(3),
                            LosePercent = reader.GetDecimal(4),
                            TotalArrears = reader.GetDecimal(5),
                            TotalDue = reader.GetDecimal(6),
                            TotalPayments = reader.GetDecimal(7),
                            TotalRemaining = reader.GetDecimal(8),
                            ReadingValue = reader.GetString(9)
                        });
                    }
                }
            }

            return Ok(list);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "خطأ في جلب تقرير الصناديق", error = ex.Message });
        }
    }
}
