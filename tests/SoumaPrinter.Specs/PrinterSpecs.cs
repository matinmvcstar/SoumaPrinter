using SoumaPrinter;

internal static class PrinterSpecs
{
    internal static void Run(Action<bool, string> check, Action<Action, string> denied)
    {
        var tenant = Guid.NewGuid();
        var actor = Guid.NewGuid();
        var now = DateTime.UtcNow;
        PrinterClient Client(string name)
        {
            var c = PrinterClient.Create(tenant, name, name);
            c.Approve(actor);
            return c;
        }

        var client = Client("PC1");
        var other = Client("PC2");
        var p = new Printer(client, " P1 ", "  شعبه ", " Laser ");
        var second = new Printer(other, "P2", "Second", "Laser");
        var s = new PrinterStatus(p);
        PrinterCommand Command(Control cmd) => new(s, cmd, Guid.NewGuid(), actor, now);
        void Send(Control cmd) => Command(cmd).Execute(p, s, now);
        void Beat() => s.Heartbeat(s.BootId, now, true, true);

        check(p.Code == "P1" && p.Title == "شعبه" && p.HardwareModel == "Laser", "printer normalized");
        check(p.Active && p.Locked && p.Duplex && p.TimeoutSeconds == 60, "printer defaults");
        denied(() => new Printer(client, "", "T", "M"), "blank printer code");
        denied(() => new Printer(client, new string('A', 61), "T", "M"), "printer code length");
        denied(() => new Printer(client, "P", new string('A', 151), "M"), "printer title length");
        denied(() => new Printer(client, "P", "T", new string('A', 101)), "hardware model length");
        p.Rename("New");
        denied(() => p.Rename(" "), "blank rename");
        check(p.Title == "New", "failed printer rename preserves title");
        denied(() => p.ChangeTimeout(new PrinterStatus(second), 30), "wrong printer status");
        denied(() => p.ChangeTimeout(s, 0), "zero timeout");
        denied(() => p.ChangeTimeout(s, 61), "excess timeout");
        p.ChangeTimeout(s, 1);
        check(p.TimeoutSeconds == 1, "minimum timeout");
        p.ChangeTimeout(s, 60);
        p.SetDuplex(s, false);
        denied(p.EnsureDuplexSupported, "simplex device");
        p.SetDuplex(s, true);
        check(p.SupportsDuplex(), "duplex enabled");
        p.SetSdkVersion(s, "1.0");
        denied(() => p.SetSdkVersion(s, new string('A', 51)), "SDK length");
        denied(() => p.SetSdkVersion(s, "نسخه"), "SDK non ASCII");
        check(p.SdkVersion == "1.0", "preserve SDK version");
        p.ChangeSettings(s, "{}");
        foreach (var bad in new[] { "{", "[]", "null", """{"x":1,"x":2}""" })
            denied(() => p.ChangeSettings(s, bad), "invalid printer settings " + bad);
        check(p.SettingsJson == "{}", "preserve settings");
        p.ClearSettings(s);
        check(!p.HasSettings(), "clear settings");

        check(!p.MatchesHardwareIdentity(null, null), "missing hardware identity");
        p.SetHardwareIdentity(s, null, " D ");
        check(p.MatchesHardwareIdentity(null, "D") && !p.MatchesHardwareIdentity(null, "X"), "dongle only");
        p.SetHardwareIdentity(s, "S", null);
        check(p.MatchesHardwareIdentity("S", null), "serial only");
        p.SetHardwareIdentity(s, "S", "D");
        denied(() => p.SetHardwareIdentity(s, "X", new string('D', 101)), "dongle length");
        denied(() => p.SetHardwareIdentity(s, new string('S', 101), null), "serial length");
        check(p.MatchesHardwareIdentity("S", "D"), "identity preserved");
        denied(() => p.EnsureHardwareIdentity("X", "D"), "wrong serial");
        denied(() => p.EnsureHardwareIdentity("S", "X"), "wrong dongle");
        denied(() => Send(Control.Unlock), "missing heartbeat");
        s.Heartbeat(s.BootId, now, true, false);
        denied(() => Send(Control.Unlock), "invalid license");
        Beat();
        now = now.AddSeconds(30);
        denied(() => Send(Control.Unlock), "expired heartbeat");
        Beat();
        var stale = Command(Control.Unlock);
        var boot = s.BootId;
        p.SetHardwareIdentity(s, "Changed", "D");
        check(s.BootId != boot && s.HeartbeatUtc == null && !s.LicenseValid && !s.DeviceReady, "invalidate hardware session");
        denied(() => s.Heartbeat(boot, now, true, true), "old hardware heartbeat");
        Beat();
        stale.Execute(p, s, now);
        check(p.Locked && stale.CommandStatus == 5, "old hardware unlock expired");
        Send(Control.Unlock);
        check(p.IsEnabledForPrinting(), "fresh session unlocked");
        denied(() => p.SetHardwareIdentity(s, null, null), "unlocked identity change");
        denied(() => p.ChangeSettings(s, "{}"), "unlocked settings");
        denied(() => p.SetDuplex(s, false), "unlocked duplex");
        denied(() => p.ChangeTimeout(s, 30), "unlocked timeout");
        Send(Control.Start);
        denied(() => p.Deactivate(s), "running queue deactivation");
        denied(() => Send(Control.Unlock), "running queue unlock");
        Send(Control.Stop);
        p.Deactivate(s);
        check(!p.Active && p.Locked, "deactivation locks device");
        Beat();
        denied(() => Send(Control.Unlock), "inactive device unlock");
        denied(() => p.Activate(other), "foreign activation");
        client.Deactivate();
        denied(() => p.Activate(client), "unapproved activation");
        client.Activate();
        p.Activate(client);
        check(p.Active && p.Locked, "reactivation stays locked");
        p.ChangeHardwareModel(s, "NewModel");
        check(p.HardwareModel == "NewModel" && !s.LicenseValid, "model requires new license status");

        var region = new Region(tenant, "01", "Region");
        var a = region.AddBranch("01", "A");
        var b = region.AddBranch("02", "B");
        var c = new Region(tenant, "02", "Other").AddBranch("03", "C");
        var foreign = new Region(Guid.NewGuid(), "01", "External").AddBranch("01", "A");
        check(!p.HasAnyBranch() && !p.HasBranch(Guid.Empty), "empty assignments");
        denied(() => p.EnsureBranchAssigned(a), "unassigned branch");
        var link = p.AssignBranch(a);
        check(link.TenantId == tenant && link.Id != Guid.Empty && link.Matches(p, a), "branch link ownership");
        check(p.GetBranchAssignment(a) == link && p.GetBranchAssignment(a.Id) == link, "assignment lookup");
        denied(() => link.EnsurePrinter(second), "wrong printer on branch link");
        denied(() => link.EnsureBranch(b), "wrong branch on link");
        denied(() => link.EnsureAssignment(p, foreign), "foreign assignment");
        denied(() => p.AssignBranch(a), "duplicate branch");
        denied(() => p.AssignBranches([]), "empty branch group");
        denied(() => p.AssignBranches([b, b]), "duplicate in branch group");
        denied(() => p.AssignBranches([b, a]), "existing branch in group");
        denied(() => p.AssignBranches([b, foreign]), "foreign branch in group");
        denied(() => p.RemoveBranch(foreign), "foreign removal");
        check(p.GetBranchCount() == 1 && !p.HasBranch(b), "branch batch atomic");
        var batch = p.AssignBranches([b, c]);
        check(batch.Count == 2 && p.GetBranchIds().ToHashSet().SetEquals([a.Id,b.Id,c.Id]), "branch group assigned");
        var shared = second.AssignBranch(a);
        check(shared.Id != link.Id && shared.BranchId == link.BranchId, "shared branch independent links");
        a.Rename("Renamed");
        check(p.HasBranch(a) && second.HasBranch(a), "branch rename preserves links");
        check(p.RemoveBranch(a.Id) == link && second.HasBranch(a), "independent removal");
        denied(() => p.RemoveBranch(a), "repeated branch removal");
        check(p.AssignBranch(a).Id != link.Id, "new identity after reassignment");
    }
}
