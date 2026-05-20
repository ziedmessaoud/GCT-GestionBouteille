import 'package:dio/dio.dart';
import '../../../../core/errors/app_exception.dart';
import '../../../../core/network/api_client.dart';
import '../../../../core/network/endpoints.dart';
import '../models/dashboard_summary_dto.dart';

class DashboardRemoteDatasource {
  final Dio _dio;
  DashboardRemoteDatasource({Dio? dio}) : _dio = dio ?? ApiClient.instance;

  Future<DashboardSummaryDto> getSummary() async {
    try {
      final response = await _dio.get(Endpoints.dashboardSummary);
      return DashboardSummaryDto.fromJson(response.data as Map<String, dynamic>);
    } on DioException catch (e) {
      final msg = e.response?.data?['message'] as String?
          ?? '[${e.type.name}] ${e.message ?? 'Erreur serveur'}';
      // ignore: avoid_print
      print('[DASHBOARD] error — type:${e.type} code:${e.response?.statusCode} msg:${e.message}');
      throw ServerException(msg, statusCode: e.response?.statusCode);
    }
  }
}
