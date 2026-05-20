class AppException implements Exception {
  final String message;
  final int?   statusCode;
  const AppException(this.message, {this.statusCode});

  @override
  String toString() => 'AppException($statusCode): $message';
}

class ServerException  extends AppException { const ServerException(super.msg, {super.statusCode}); }
class NetworkException extends AppException { const NetworkException(super.msg); }
class AuthException    extends AppException { const AuthException(super.msg, {super.statusCode}); }
