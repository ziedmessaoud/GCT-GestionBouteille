import '../../domain/entities/auth_user.dart';

class LoginResponseDto {
  final String       accessToken;
  final String       refreshToken;
  final int          expiresIn;
  final DateTime     expiresAt;
  final int          userId;
  final String       username;
  final String       role;
  final List<String> permissions;

  const LoginResponseDto({
    required this.accessToken,
    required this.refreshToken,
    required this.expiresIn,
    required this.expiresAt,
    required this.userId,
    required this.username,
    required this.role,
    required this.permissions,
  });

  factory LoginResponseDto.fromJson(Map<String, dynamic> json) {
    final d = json['data'] as Map<String, dynamic>? ?? json;
    return LoginResponseDto(
      accessToken:  d['accessToken']  as String,
      refreshToken: d['refreshToken'] as String,
      expiresIn:    d['expiresIn']    as int,
      expiresAt:    DateTime.parse(d['expiresAt'] as String),
      userId:       d['userId']       as int,
      username:     d['username']     as String,
      role:         d['role']         as String,
      permissions:  (d['permissions'] as List).cast<String>(),
    );
  }

  AuthUser toDomain() => AuthUser(
    userId:       userId,
    username:     username,
    role:         role,
    permissions:  permissions,
    accessToken:  accessToken,
    refreshToken: refreshToken,
    expiresAt:    expiresAt,
  );
}
