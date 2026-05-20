using System;
using System.Threading.Tasks;
using Hakim.GestionBouteille.Auth;
using Hakim.GestionBouteille.Data;

namespace Hakim.GestionBouteille.Services
{
	/// <summary>
	/// Central service for writing audit log entries.
	/// Call <c>AuditService.Log(...)</c> from anywhere in the application.
	/// This method NEVER throws — audit failures are silently swallowed.
	/// </summary>
	public static class AuditService
	{
		/// <summary>
		/// Writes one audit entry for the currently logged-in user.
		/// Runs asynchronously — never blocks the calling thread.
		/// </summary>
		/// <param name="action">Short action code: LOGIN, LOGOUT, VIEW, CREATE, UPDATE, DELETE.</param>
		/// <param name="module">Module / form name where the action occurred.</param>
		/// <param name="description">Human-readable description of what happened.</param>
		/// <param name="entityId">Optional primary key of the affected record.</param>
		public static void Log(
			string action,
			string module,
			string description,
			int?   entityId = null)
		{
			// Capture session values on the calling (UI) thread before switching contexts
			int    userId   = SessionManager.UserId;
			string username = !string.IsNullOrEmpty(SessionManager.Username)
			                      ? SessionManager.Username
			                      : "SYSTEM";
			string machine  = Environment.MachineName;

			Task.Run(() =>
			{
				try
				{
					var log = new AuditLogs();
					log.UserId      = userId;
					log.Username    = username;
					log.ActionType  = action;
					log.Module      = module;
					log.Description = description;
					log.EntityId    = entityId;
					log.MachineName = machine;
					log.IPAddress   = "LOCAL";
					log.Insert();
				}
				catch
				{
					// NEVER crash the application because of an audit failure
				}
			});
		}
	}
}
