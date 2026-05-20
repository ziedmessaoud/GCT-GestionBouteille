import 'package:dio/dio.dart';
import '../../../../core/errors/app_exception.dart';
import '../../../../core/network/api_client.dart';
import '../../../../core/network/endpoints.dart';
import '../models/bottle_dto.dart';

class BottlesRemoteDatasource {
  final Dio _dio;
  BottlesRemoteDatasource({Dio? dio}) : _dio = dio ?? ApiClient.instance;

  Future<Map<String, dynamic>> getBottles({
    int     page         = 0,
    int     size         = 20,
    String? filter,
    int?    type,
    String? manufacturer,
  }) async {
    try {
      final response = await _dio.get(Endpoints.bottles, queryParameters: {
        'page':         page,
        'size':         size,
        if (filter?.isNotEmpty == true)       'filter':       filter,
        if (type != null)                     'type':         type,
        if (manufacturer?.isNotEmpty == true) 'manufacturer': manufacturer,
      });
      return response.data['data'] as Map<String, dynamic>;
    } on DioException catch (e) {
      throw ServerException(
        e.response?.data?['message'] as String? ?? 'Erreur serveur',
        statusCode: e.response?.statusCode,
      );
    }
  }

  Future<BottleDto?> getBottleByUid(int uid) async {
    try {
      final response = await _dio.get(Endpoints.bottleDetail(uid));
      final data = response.data['data'];
      if (data == null) return null;
      return BottleDto.fromJson(data as Map<String, dynamic>);
    } on DioException catch (e) {
      if (e.response?.statusCode == 404) return null;
      throw ServerException(
        e.response?.data?['message'] as String? ?? 'Erreur serveur',
        statusCode: e.response?.statusCode,
      );
    }
  }

  Future<List<BottleEventDto>> getHistory(int uid, {int? operation}) async {
    try {
      final response = await _dio.get(
        Endpoints.bottleHistory(uid),
        queryParameters: {if (operation != null) 'operation': operation},
      );
      final list = response.data['data'] as List? ?? [];
      return list
          .cast<Map<String, dynamic>>()
          .map(BottleEventDto.fromJson)
          .toList();
    } on DioException catch (e) {
      throw ServerException(
        e.response?.data?['message'] as String? ?? 'Erreur serveur',
        statusCode: e.response?.statusCode,
      );
    }
  }
}
