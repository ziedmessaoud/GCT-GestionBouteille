import 'package:dio/dio.dart';
import '../../../../core/errors/app_exception.dart';
import '../../../../core/network/api_client.dart';
import '../../../../core/network/endpoints.dart';
import '../models/login_response_dto.dart';

class AuthRemoteDatasource {
  final Dio _dio;
  AuthRemoteDatasource({Dio? dio}) : _dio = dio ?? ApiClient.instance;

  Future<LoginResponseDto> login(
    String username,
    String password,
    String? deviceInfo,
  ) async {
    try {
      final response = await _dio.post(Endpoints.login, data: {
        'username':   username,
        'password':   password,
        if (deviceInfo != null) 'deviceInfo': deviceInfo,
      });
      return LoginResponseDto.fromJson(response.data as Map<String, dynamic>);
    } on DioException catch (e) {
      final code = e.response?.statusCode;
      final msg  = e.response?.data?['message'] as String?
          ?? '[${e.type.name}] ${e.message ?? 'Erreur réseau'}';
      // ignore: avoid_print
      print('[AUTH] login error — type:${e.type} code:$code msg:${e.message}');
      throw ServerException(msg, statusCode: code);
    }
  }

  Future<LoginResponseDto> refresh(String refreshToken) async {
    try {
      final response = await _dio.post(Endpoints.refresh, data: {
        'refreshToken': refreshToken,
      });
      return LoginResponseDto.fromJson(response.data as Map<String, dynamic>);
    } on DioException catch (e) {
      final code = e.response?.statusCode;
      final msg  = e.response?.data?['message'] as String? ?? 'Session expirée';
      throw ServerException(msg, statusCode: code);
    }
  }

  Future<void> logout(String refreshToken) async {
    try {
      await _dio.post(Endpoints.logout, data: {'refreshToken': refreshToken});
    } catch (_) {
      // logout must never throw
    }
  }
}
