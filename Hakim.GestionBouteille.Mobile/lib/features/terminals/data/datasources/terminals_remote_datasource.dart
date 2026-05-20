import 'package:dio/dio.dart';
import '../../../../core/errors/app_exception.dart';
import '../../../../core/network/api_client.dart';
import '../../../../core/network/endpoints.dart';
import '../models/terminal_dto.dart';

class TerminalsRemoteDatasource {
  final Dio _dio;
  TerminalsRemoteDatasource({Dio? dio}) : _dio = dio ?? ApiClient.instance;

  Future<List<TerminalDto>> getTerminals() async {
    try {
      final response = await _dio.get(Endpoints.terminals);
      final list = response.data['data'] as List? ?? [];
      return list
          .cast<Map<String, dynamic>>()
          .map(TerminalDto.fromJson)
          .toList();
    } on DioException catch (e) {
      throw ServerException(
        e.response?.data?['message'] as String? ?? 'Erreur serveur',
        statusCode: e.response?.statusCode,
      );
    }
  }
}
