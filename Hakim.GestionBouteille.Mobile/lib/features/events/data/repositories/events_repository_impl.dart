import 'package:dartz/dartz.dart';
import '../../../../core/errors/app_exception.dart';
import '../../../../core/errors/failure.dart';
import '../../../bottles/domain/entities/paged_result.dart';
import '../../domain/entities/event.dart';
import '../../domain/repositories/i_events_repository.dart';
import '../datasources/events_remote_datasource.dart';

class EventsRepositoryImpl implements IEventsRepository {
  final EventsRemoteDatasource _remote;
  EventsRepositoryImpl(this._remote);

  @override
  Future<Either<Failure, PagedResult<BottleEvent>>> getEvents({
    int page = 0, int size = 20,
    DateTime? from, DateTime? to, int? operation,
  }) async {
    try {
      final result = await _remote.getEvents(
        page: page, size: size, from: from, to: to, operation: operation,
      );
      return Right(result);
    } on ServerException catch (e) {
      return Left(ServerFailure(e.message));
    } catch (_) {
      return Left(const ServerFailure('Erreur inattendue'));
    }
  }
}
