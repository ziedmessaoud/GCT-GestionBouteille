import 'package:dio/dio.dart';
import 'package:intl/intl.dart';
import '../../../../core/errors/app_exception.dart';
import '../../../../core/network/api_client.dart';
import '../../../../core/network/endpoints.dart';
import '../../../../core/utils/operation_helper.dart';
import '../../../bottles/domain/entities/paged_result.dart';
import '../../domain/entities/event.dart';

class EventsRemoteDatasource {
  final Dio _dio;
  final _fmt = DateFormat("yyyy-MM-dd'T'HH:mm:ss");

  EventsRemoteDatasource({Dio? dio}) : _dio = dio ?? ApiClient.instance;

  Future<PagedResult<BottleEvent>> getEvents({
    int page = 0, int size = 20,
    DateTime? from, DateTime? to, int? operation,
  }) async {
    try {
      final response = await _dio.get(Endpoints.events, queryParameters: {
        'page': page,
        'size': size,
        if (from      != null) 'from':      _fmt.format(from),
        if (to        != null) 'to':        _fmt.format(to),
        if (operation != null) 'operation': operation,
      });

      final data  = response.data['data'] as Map<String, dynamic>;
      final items = (data['items'] as List)
          .cast<Map<String, dynamic>>()
          .map(_mapEvent)
          .toList();

      return PagedResult<BottleEvent>(
        items:      items,
        page:       data['page']       as int,
        pageSize:   data['pageSize']   as int,
        totalCount: data['totalCount'] as int,
      );
    } on DioException catch (e) {
      throw ServerException(
        e.response?.data?['message'] as String? ?? 'Erreur serveur',
        statusCode: e.response?.statusCode,
      );
    }
  }

  BottleEvent _mapEvent(Map<String, dynamic> json) {
    final cmd = (json['command'] as num).toInt();
    return BottleEvent(
      id:            json['id']            as String,
      uid:           (json['uid']          as num).toInt(),
      command:       cmd,
      operation:     OperationHelper.commandToName(cmd),
      site:          json['site']          as String?,
      manufacturer:  json['manufacturer']  as String?,
      weight:        (json['weight']       as num?)?.toDouble(),
      controlResult: json['controlResult'] as String?,
      currentDate:   DateTime.parse(json['currentDate'] as String),
      previousDate:  json['previousDate']  != null
          ? DateTime.tryParse(json['previousDate'] as String) : null,
      nextDate:      json['nextDate']      != null
          ? DateTime.tryParse(json['nextDate'] as String) : null,
    );
  }
}
