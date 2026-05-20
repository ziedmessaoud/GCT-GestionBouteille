import 'package:dartz/dartz.dart';
import '../../../../core/errors/app_exception.dart';
import '../../../../core/errors/failure.dart';
import '../../../../core/storage/secure_storage.dart';
import '../../domain/entities/auth_user.dart';
import '../../domain/repositories/i_auth_repository.dart';
import '../datasources/auth_remote_datasource.dart';

class AuthRepositoryImpl implements IAuthRepository {
  final AuthRemoteDatasource _remote;
  AuthRepositoryImpl(this._remote);

  @override
  Future<Either<Failure, AuthUser>> login(
    String username,
    String password,
    String? deviceInfo,
  ) async {
    try {
      final dto  = await _remote.login(username, password, deviceInfo);
      final user = dto.toDomain();
      await SecureStorage.saveTokens(
        accessToken:  dto.accessToken,
        refreshToken: dto.refreshToken,
      );
      return Right(user);
    } on ServerException catch (e) {
      return Left(ServerFailure(e.message));
    } catch (_) {
      return Left(const ServerFailure('Erreur inattendue'));
    }
  }

  @override
  Future<Either<Failure, AuthUser>> refresh(String refreshToken) async {
    try {
      final dto  = await _remote.refresh(refreshToken);
      final user = dto.toDomain();
      await SecureStorage.saveTokens(
        accessToken:  dto.accessToken,
        refreshToken: dto.refreshToken,
      );
      return Right(user);
    } on ServerException catch (e) {
      return Left(AuthFailure(e.message));
    } catch (_) {
      return Left(const AuthFailure('Session expirée'));
    }
  }

  @override
  Future<void> logout(String refreshToken) async {
    await _remote.logout(refreshToken);
    await SecureStorage.clearTokens();
  }

  @override
  Future<AuthUser?> restoreSession() async {
    final access  = await SecureStorage.getAccessToken();
    final refresh = await SecureStorage.getRefreshToken();
    if (access == null || refresh == null) return null;
    return AuthUser(
      userId:       0,
      username:     '',
      role:         '',
      permissions:  [],
      accessToken:  access,
      refreshToken: refresh,
      expiresAt:    DateTime.now().add(const Duration(minutes: 15)),
    );
  }
}
