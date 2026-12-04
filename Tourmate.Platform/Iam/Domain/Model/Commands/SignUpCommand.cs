using Tourmate.Platform.Iam.Domain.Model.ValueObjects;

namespace Tourmate.Platform.Iam.Domain.Model.Commands;

/**
 * <summary>
 *     The sign up command
 * </summary>
 * <remarks>
 *     This command object includes the username and password to sign up
 * </remarks>
 */
public record SignUpCommand(string Username, string Password, ERoles Role);