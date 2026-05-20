import '../repositories/i_auth_repository.dart';

class LogoutUseCase {
  final IAuthRepository _repo;
  const LogoutUseCase(this._repo);

  Future<void> call(String refreshToken) => _repo.logout(refreshToken);
}
