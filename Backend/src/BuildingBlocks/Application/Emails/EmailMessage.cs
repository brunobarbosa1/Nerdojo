namespace Service.Kanban.Study.BuildingBlocks.Application.Emails;

public sealed record EmailMessage(string To, string Subject, string Content);
