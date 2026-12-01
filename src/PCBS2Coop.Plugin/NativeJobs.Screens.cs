using Il2CppInterop.Runtime;
using UnityEngine;

namespace PCBS2Coop;

/// <summary>
/// The guest's e-mail screens after it took the host's jobs and inbox. The game's e-mail app keeps its own row lists,
/// filled through <c>CareerStatus.RegisterEmailListener</c>, and skips an e-mail only when that same object is in them
/// (<c>CreateRowsForEmail</c>, 0x8FD8F0). The host's lists are new objects, so the app kept its old rows and listed every
/// e-mail twice the next time it registered (<c>UpdateStatus</c>, 0x903D80), and a click mirrored by position hit another
/// e-mail on the other game (game run, November 30, 2026). So the rows are emptied and filled again from the new lists;
/// the open folder, scroll and selection stay.
/// </summary>
internal sealed partial class NativeJobs
{
    private static void RefreshInboxes(CareerStatus.State d)
    {
        var count = 0;
        // Also apps whose window is minimised or whose tablet is away: they come back with the rows they keep.
        foreach (var app in Resources.FindObjectsOfTypeAll<EmailApp>())
        {
            try
            {
                if (app == null || !app.gameObject.scene.IsValid() || app.m_status == null || app.m_inboxRows == null) continue;
                NativeProjection.Run(() => Refill(app, d));
                count++;
            }
            catch (Exception e) { Plugin.Logger.LogWarning("[jobs] an inbox could not show the new e-mails: " + e); }
        }
        if (count > 0) Plugin.Logger.LogInfo($"[jobs] refilled {count} inbox screen(s).");
        try { NativeCommerce.Current?.FollowBaskets(); }
        catch (Exception e) { Plugin.Logger.LogWarning("[jobs] the job baskets could not follow: " + e.Message); }
    }

    private static void Refill(EmailApp app, CareerStatus.State d)
    {
        // Before the rows are emptied: without it they could not be filled again.
        var handler = Il2CppSystem.Delegate.CreateDelegate(Il2CppType.Of<CareerStatus.EmailAddedHandler>(), app, "CreateRowsForEmail")
            ?.TryCast<CareerStatus.EmailAddedHandler>() ?? throw new MissingMethodException(nameof(EmailApp), "CreateRowsForEmail");
        var shown = app.m_pane?.m_email;
        var (selected, pane, tagged) = (Renewed(app.m_selectedEmail, d), Renewed(shown, d), Renewed(app.m_emailToTag, d));
        var changed = shown != null && pane != null && !SameButtons(shown, pane);
        foreach (var rows in new[] { app.m_inboxRows, app.m_acceptedRows, app.m_completedRows, app.m_flaggedRows, app.m_rejectedRows, app.m_deletedRows, app.m_spamRows })
            rows?.Clear();
        app.m_newEmailTally?.Clear();
        app.m_selectedEmail = selected; app.m_emailToTag = tagged;
        if (app.m_pane != null && shown != null)
        {
            if (pane == null) app.m_pane.Clear();
            app.m_pane.m_email = pane;
        }
        app.m_status.RemoveEmailListener(handler);
        app.m_status.RegisterEmailListener(handler);
        // RebuildInbox closes the open e-mail unless this is off.
        var modify = app.m_modifyValues;
        app.m_modifyValues = false;
        try { app.RebuildInbox(); }
        finally { app.m_modifyValues = modify; }
        if (app.m_pane == null || pane == null || !app.gameObject.activeInHierarchy) return;
        if (changed) app.m_pane.Set(pane); else app.m_pane.UpdateStatus();
    }

    /// <summary>The same e-mail or job in the new lists, or null when it is gone.</summary>
    private static IEmail Renewed(IEmail old, CareerStatus.State d)
    {
        if (old == null) return null;
        if (old.TryCast<Job>() is { } job) return FindJob(job.m_id)?.TryCast<IEmail>();
        if (old.TryCast<Email>() is not { } mail) return null;
        var subject = old.GetSubject();
        foreach (var list in MailLists(d))
        {
            if (list == null) continue;
            foreach (var e in list)
                if (e != null && e.m_creationTime == mail.m_creationTime && e.TryCast<IEmail>() is { } found && found.GetSubject() == subject) return found;
        }
        return null;
    }

    /// <summary>Whether an open e-mail looks and acts the same, so its pane needn't be drawn again.</summary>
    private static bool SameButtons(IEmail a, IEmail b) =>
        a.TryCast<Job>()?.m_status == b.TryCast<Job>()?.m_status && a.TryCast<Email>()?.m_removed == b.TryCast<Email>()?.m_removed;
}
