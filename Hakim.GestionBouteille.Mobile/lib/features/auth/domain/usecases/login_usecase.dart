import 'package:dartz/dartz.dart';
import '../../../../core/errors/failure.dart';
import '../entities/auth_user.dart';
import '../repositories/i_auth_repository.dart';

class LoginParams {
  final String  username;
  final String  password;
  final String? deviceInfo;

  const LoginParams({
    required this.username,
    required this.password,
    this.deviceInfo,
  });
}

class LoginUseCase {
  final IAuthRepository _repo;
  const LoginUseCase(this._repo);

  Future<Either<Failure, AuthUser>> call(LoginParams params) =>
      _repo.login(params.username, params.password, params.deviceInfo);
}
