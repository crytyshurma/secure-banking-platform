namespace BankingApp.Api.Dtos;

public class SummaryResponse
{
    public string Summary { get; set; } = string.Empty;
}

public class SuggestedReplyResponse
{
    public string Reply { get; set; } = string.Empty;
}

public class SentimentResponse
{
    // Positive, Neutral or Negative.
    public string Sentiment { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
}

public class NextActionsResponse
{
    public List<string> Actions { get; set; } = new();
}
