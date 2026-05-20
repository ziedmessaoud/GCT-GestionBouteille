import 'dart:async';
import 'package:dio/dio.dart';
import '../storage/secure_storage.dart';
import 'endpoints.dart';

class JwtInterceptor extends Interceptor {
  Completer<String>? _refreshCompleter;

  @override
  Future<void> onRequest(
    RequestOptions options,
    RequestInterceptorHandler handler,
  ) async {
    final token = await SecureStorage.getAccessToken();
    if (token != null) {
      options.headers['Authorization'] = 'Bearer $token';
    }
    handler.next(options);
  }

  @override
  Future<void> onError(
    DioException err,
    ErrorInterceptorHandler handler,
  ) async {
    if (err.response?.statusCode != 401) {
      return handler.next(err);
    }

    // If a refresh is already in progress, wait for it then retry
    if (_refreshCompleter != null) {
      try {
        final newToken = await _refreshCompleter!.future;
        err.requestOptions.headers['Authorization'] = 'Bearer $newToken';
        final retried = await Dio(BaseOptions(baseUrl: Endpoints.baseUrl))
            .fetch(err.requestOptions);
        return handler.resolve(retried);
      } catch (_) {
        return handler.next(err);
      }
    }

    _refreshCompleter = Completer<String>();
    try {
      final refreshToken = await SecureStorage.getRefreshToken();
      if (refreshToken == null) {
        await SecureStorage.clearTokens();
        _refreshCompleter!.completeError('no_refresh_token');
        return handler.next(err);
      }

      final refreshDio = Dio(BaseOptions(baseUrl: Endpoints.baseUrl));
      final response = await refreshDio.post(
        Endpoints.refresh,
        data: {'refreshToken': refreshToken},
      );

      final responseData = response.data['data'] as Map<String, dynamic>;
      final newAccess    = responseData['accessToken']  as String;
      final newRefresh   = responseData['refreshToken'] as String;

      await SecureStorage.saveTokens(
        accessToken:  newAccess,
        refreshToken: newRefresh,
      );

      _refreshCompleter!.complete(newAccess);

      err.requestOptions.headers['Authorization'] = 'Bearer $newAccess';
      final retried = await Dio(BaseOptions(baseUrl: Endpoints.baseUrl))
          .fetch(err.requestOptions);
      handler.resolve(retried);
    } catch (_) {
      await SecureStorage.clearTokens();
      _refreshCompleter!.completeError('refresh_failed');
      handler.next(err);
    } finally {
      _refreshCompleter = null;
    }
  }
}
