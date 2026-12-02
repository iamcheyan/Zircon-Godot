using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Reflection;
using Godot;
using Library;
using ZirconClient.Controls;
using ZirconClient.Network;
using S = Library.Network.ServerPackets;

/// <summary>Regression checks for mail controls, login packets and guild roster updates.</summary>
public partial class CommunicationMailChecks : SceneTree
{
    private const BindingFlags Instance = BindingFlags.Instance | BindingFlags.NonPublic;

    public override async void _Initialize()
    {
        await ToSignal(this, SignalName.ProcessFrame);
        var dialog = new CommunicationDialog();
        Root.AddChild(dialog);
        int result = 0;
        try
        {
            dialog.Show();
            dialog.ShowSendPage();
            await ToSignal(this, SignalName.ProcessFrame);
            var send = Field<DXButton>(dialog, "_sendButton");
            var recipient = Field<DXTextInput>(dialog, "_recipient");
            Check(!send.Enabled, "empty recipient disables send");
            EditText(recipient, "MailTest");
            Check(send.Enabled, "typing a valid recipient enables send with the default gold");

            dialog.ShowInboxPage();
            dialog.ShowSendPage();
            var gold = Field<DXTextInput>(dialog, "_gold");
            var body = Field<DXControl>(dialog, "_body");
            Check(gold.Text == "0", "reopened compose defaults gold to zero");
            Check(gold.Location.Y + gold.Size.Y <= body.Size.Y, "gold input fits inside the clipped compose area");
            EditText(Field<DXTextInput>(dialog, "_recipient"), "MailTest");
            EditText(gold, "-1");
            Check(!send.Enabled, "negative gold disables send");
            EditText(gold, "0");
            Check(send.Enabled, "correcting gold re-enables send on the reopened compose page");

            dialog.AddMail(new ClientMailInfo { Index = 1, Sender = "MailTest", Subject = "QA", Opened = true });
            dialog.ShowMail(1);
            Check(!Field<DXButton>(dialog, "_receivedCollectAll").Visible && !Field<DXButton>(dialog, "_receivedDeleteAll").Visible
                && !Field<DXButton>(dialog, "_receivedNew").Visible, "inbox actions do not overlap the read actions");
            dialog.AddMail(new ClientMailInfo { Index = 2, Sender = "NpcAudit", Subject = "New", Opened = true });
            Check(Field<DXButton>(dialog, "_readReplyButton").Visible, "incoming mail does not close the message being read");
            typeof(CommunicationDialog).GetMethod("ReplyMail", Instance).Invoke(dialog, new object[] { null, EventArgs.Empty });
            Check(Field<DXTextInput>(dialog, "_recipient").Text == "MailTest" && send.Enabled,
                "reply targets the open message and enables send with default gold");
            CheckStartupPackets();
            CheckGuildRoster();
        }
        catch (Exception error)
        {
            GD.PrintErr(error);
            result = 1;
        }
        finally { dialog.QueueFree(); }
        await ToSignal(this, SignalName.ProcessFrame);
        Quit(result);
    }

    private static void CheckStartupPackets()
    {
        using var socket = new TcpClient(AddressFamily.InterNetwork);
        var connection = new ServerConnection(socket);
        connection.Process(new S.GuildInfo { Guild = new ClientGuildInfo { GuildName = "QA" } });
        connection.Process(new S.MailList { Mail = new List<ClientMailInfo> { new() { Index = 1 } } });
        connection.Process(new S.MailNew { Mail = new ClientMailInfo { Index = 2 } });
        var received = new List<string>();
        connection.GuildInfoEvent += packet => received.Add(packet.Guild.GuildName);
        connection.MailListEvent += mails => received.Add($"list:{mails.Single().Index}");
        connection.MailNewEvent += mail => received.Add($"new:{mail.Index}");
        connection.StopPendingPacketBuffering();
        connection.ReplayPendingSocialPackets();
        connection.ReplayPendingSocialPackets();
        connection.Process(new S.MailNew { Mail = new ClientMailInfo { Index = 3 } });
        Check(received.SequenceEqual(new[] { "QA", "list:1", "new:2", "new:3" }),
            "startup guild and mail packets replay once in order, then dispatch live");
    }

    private void CheckGuildRoster()
    {
        var guild = new GuildDialog();
        Root.AddChild(guild);
        try
        {
            guild.ApplyGuild(new ClientGuildInfo { Members = new List<ClientGuildMemberInfo> { new() { Index = 1, Name = "NpcAudit" } } });
            guild.ApplyGuildUpdate(new S.GuildUpdate { Members = new List<ClientGuildMemberInfo> { new() { Index = 2, Name = "MailTest" } } });
            Check(guild.Guild.Members.Select(m => m.Index).SequenceEqual(new[] { 1, 2 }), "join delta keeps the existing guild member");
            guild.ApplyGuildUpdate(new S.GuildUpdate { Members = new List<ClientGuildMemberInfo> { new() { Index = 2, Name = "MailTest", Rank = "QA" } } });
            Check(guild.Guild.Members.Count == 2 && guild.Guild.Members[1].Rank == "QA", "rank delta updates a member without duplicating it");
            guild.ApplyGuildUpdate(new S.GuildUpdate { Members = new List<ClientGuildMemberInfo>() });
            Check(guild.Guild.Members.Count == 2, "guild settings update leaves the roster intact");
            guild.RemoveGuildMember(2);
            Check(guild.Guild.Members.Single().Index == 1, "member removal keeps the rest of the roster");
        }
        finally { guild.QueueFree(); }
    }

    private static T Field<T>(CommunicationDialog dialog, string name) where T : class
        => (T)typeof(CommunicationDialog).GetField(name, Instance).GetValue(dialog);

    private static void EditText(DXTextInput input, string value)
    {
        var edit = input.GetChild<LineEdit>(0);
        edit.Text = value;
        edit.EmitSignal(LineEdit.SignalName.TextChanged, value);
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
        GD.Print("PASS: " + message);
    }
}
