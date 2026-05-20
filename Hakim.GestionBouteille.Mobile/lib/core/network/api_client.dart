import 'package:dio/dio.dart';
import 'endpoints.dart';
import 'jwt_interceptor.dart';

class ApiClient {
  ApiClient._();

  static final Dio instance = Dio(
    BaseOptions(
      baseUrl:        Endpoints.baseUrl,
      connectTimeout: const Duration(seconds: 10),
      receiveTimeout: const Duration(seconds: 15),
      headers: {'Content-Type': 'application/json'},
    ),
  )..interceptors.addAll([
      JwtInterceptor(),
      LogInterceptor(requestBody: true, responseBody: true, logPrint: _log),
    ]);

  static void _log(Object obj) {
    // ignore in production
    // ignore: avoid_print
    print('[API] $obj');
  }
}
