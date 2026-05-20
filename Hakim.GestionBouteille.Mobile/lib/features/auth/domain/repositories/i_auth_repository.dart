import 'package:dartz/dartz.dart';
import '../../../../core/errors/failure.dart';
import '../entities/auth_user.dart';

abstract class IAuthRepository {
  Future<Either<Failure, AuthUser>> login(
    String username,
    String password,
    String? deviceInfo,
  );

  Future<Either<Failure, AuthUser>> refresh(String refreshToken);

  Future<void> logout(String refreshToken);

  Future<AuthUser?> restoreSession();
}
