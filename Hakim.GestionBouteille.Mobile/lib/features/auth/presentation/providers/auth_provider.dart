import 'package:flutter_riverpod/flutter_riverpod.dart';
import '../../data/datasources/auth_remote_datasource.dart';
import '../../data/repositories/auth_repository_impl.dart';
import '../../domain/entities/auth_user.dart';
import '../../domain/repositories/i_auth_repository.dart';
import '../../domain/usecases/login_usecase.dart';
import '../../domain/usecases/logout_usecase.dart';

// ── Dependency providers ───────────────────────────────────────────────────────

final authRemoteDatasourceProvider =
    Provider<AuthRemoteDatasource>((ref) => AuthRemoteDatasource());

final authRepositoryProvider = Provider<IAuthRepository>((ref) =>
    AuthRepositoryImpl(ref.read(authRemoteDatasourceProvider)));

final loginUseCaseProvider =
    Provider<LoginUseCase>((ref) => LoginUseCase(ref.read(authRepositoryProvider)));

final logoutUseCaseProvider =
    Provider<LogoutUseCase>((ref) => LogoutUseCase(ref.read(authRepositoryProvider)));

// ── Auth State ─────────────────────────────────────────────────────────────────

sealed class AuthState {
  const AuthState();
}

class AuthInitial       extends AuthState { const AuthInitial(); }
class AuthLoading       extends AuthState { const AuthLoading(); }
class AuthAuthenticated extends AuthState {
  final AuthUser user;
  const AuthAuthenticated(this.user);
}
class AuthError         extends AuthState {
  final String message;
  const AuthError(this.message);
}
class AuthUnauthenticated extends AuthState { const AuthUnauthenticated(); }

// ── Auth Notifier ──────────────────────────────────────────────────────────────

class AuthNotifier extends StateNotifier<AuthState> {
  final LoginUseCase  _loginUseCase;
  final LogoutUseCase _logoutUseCase;
  final IAuthRepository _repo;

  AuthNotifier(this._loginUseCase, this._logoutUseCase, this._repo)
      : super(const AuthInitial()) {
    _tryRestoreSession();
  }

  Future<void> _tryRestoreSession() async {
    final user = await _repo.restoreSession();
    state = user != null
        ? AuthAuthenticated(user)
        : const AuthUnauthenticated();
  }

  Future<void> login(String username, String password, {String? deviceInfo}) async {
    state = const AuthLoading();
    final result = await _loginUseCase(
      LoginParams(username: username, password: password, deviceInfo: deviceInfo),
    );
    result.fold(
      (failure) => state = AuthError(failure.message),
      (user)    => state = AuthAuthenticated(user),
    );
  }

  Future<void> logout() async {
    final current = state;
    if (current is AuthAuthenticated) {
      await _logoutUseCase(current.user.refreshToken);
    }
    state = const AuthUnauthenticated();
  }
}

final authProvider = StateNotifierProvider<AuthNotifier, AuthState>((ref) {
  return AuthNotifier(
    ref.read(loginUseCaseProvider),
    ref.read(logoutUseCaseProvider),
    ref.read(authRepositoryProvider),
  );
});
