class AuthUser {
  final int          userId;
  final String       username;
  final String       role;
  final List<String> permissions;
  final String       accessToken;
  final String       refreshToken;
  final DateTime     expiresAt;

  const AuthUser({
    required this.userId,
    required this.username,
    required this.role,
    required this.permissions,
    required this.accessToken,
    required this.refreshToken,
    required this.expiresAt,
  });

  bool hasPermission(String permission) =>
      permissions.map((p) => p.toLowerCase()).contains(permission.toLowerCase());
}
