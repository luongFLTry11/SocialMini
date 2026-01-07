using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

var users = new ConcurrentDictionary<Guid, User>();
var friendships = new ConcurrentDictionary<Guid, List<Guid>>();
var groups = new ConcurrentDictionary<Guid, Group>();
var posts = new ConcurrentDictionary<Guid, Post>();
var messages = new ConcurrentDictionary<Guid, Message>();
var notifications = new ConcurrentDictionary<Guid, NotificationPreference>();
var calls = new ConcurrentDictionary<Guid, CallSession>();
var streams = new ConcurrentDictionary<Guid, LiveStream>();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapPost("/users", (CreateUserRequest request) =>
{
    var user = new User(Guid.NewGuid(), request.DisplayName, request.Email);
    users[user.Id] = user;
    return Results.Created($"/users/{user.Id}", user);
});

app.MapPost("/friends/request", (FriendRequest request) =>
{
    if (!users.ContainsKey(request.RequesterId) || !users.ContainsKey(request.TargetId))
    {
        return Results.NotFound("User not found");
    }

    friendships.AddOrUpdate(request.RequesterId, _ => new List<Guid> { request.TargetId },
        (_, list) =>
        {
            list.Add(request.TargetId);
            return list;
        });

    return Results.Ok(new { status = "requested" });
});

app.MapPost("/messages", (CreateMessageRequest request) =>
{
    if (!users.ContainsKey(request.SenderId) || !users.ContainsKey(request.RecipientId))
    {
        return Results.NotFound("User not found");
    }

    var message = new Message(Guid.NewGuid(), request.SenderId, request.RecipientId, request.Content, request.Reactions ?? new List<MessageReaction>());
    messages[message.Id] = message;
    return Results.Ok(message);
});

app.MapPost("/groups", (CreateGroupRequest request) =>
{
    var group = new Group(Guid.NewGuid(), request.Name, request.MemberIds ?? new List<Guid>());
    groups[group.Id] = group;
    return Results.Created($"/groups/{group.Id}", group);
});

app.MapPost("/posts", (CreatePostRequest request) =>
{
    var post = new Post(Guid.NewGuid(), request.AuthorId, request.Content, request.MediaUrls ?? new List<string>(), request.Reactions ?? new List<PostReaction>());
    posts[post.Id] = post;
    return Results.Created($"/posts/{post.Id}", post);
});

app.MapPost("/notifications/preferences", (NotificationPreferenceRequest request) =>
{
    var preference = new NotificationPreference(request.UserId, request.MuteMessages);
    notifications[request.UserId] = preference;
    return Results.Ok(preference);
});

app.MapPost("/calls", (CreateCallRequest request) =>
{
    var call = new CallSession(Guid.NewGuid(), request.HostId, request.ParticipantIds ?? new List<Guid>(), request.IsGroupCall);
    calls[call.Id] = call;
    return Results.Ok(call);
});

app.MapPost("/live-streams", (CreateLiveStreamRequest request) =>
{
    var stream = new LiveStream(Guid.NewGuid(), request.HostId, request.Title, request.IsLive);
    streams[stream.Id] = stream;
    return Results.Ok(stream);
});

app.Run();

record User(Guid Id, string DisplayName, string Email);
record Group(Guid Id, string Name, List<Guid> MemberIds);
record Message(Guid Id, Guid SenderId, Guid RecipientId, string Content, List<MessageReaction> Reactions);
record Post(Guid Id, Guid AuthorId, string Content, List<string> MediaUrls, List<PostReaction> Reactions);
record NotificationPreference(Guid UserId, bool MuteMessages);
record CallSession(Guid Id, Guid HostId, List<Guid> ParticipantIds, bool IsGroupCall);
record LiveStream(Guid Id, Guid HostId, string Title, bool IsLive);

record CreateUserRequest(string DisplayName, string Email);
record FriendRequest(Guid RequesterId, Guid TargetId);
record CreateMessageRequest(Guid SenderId, Guid RecipientId, string Content, List<MessageReaction>? Reactions);
record CreateGroupRequest(string Name, List<Guid>? MemberIds);
record CreatePostRequest(Guid AuthorId, string Content, List<string>? MediaUrls, List<PostReaction>? Reactions);
record NotificationPreferenceRequest(Guid UserId, bool MuteMessages);
record CreateCallRequest(Guid HostId, List<Guid>? ParticipantIds, bool IsGroupCall);
record CreateLiveStreamRequest(Guid HostId, string Title, bool IsLive);

record MessageReaction(Guid UserId, string Emoji);
record PostReaction(Guid UserId, string Emoji);
