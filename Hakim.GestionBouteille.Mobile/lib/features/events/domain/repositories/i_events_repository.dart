import 'package:dartz/dartz.dart';
import '../../../../core/errors/failure.dart';
import '../../../bottles/domain/entities/paged_result.dart';
import '../entities/event.dart';

abstract class IEventsRepository {
  Future<Either<Failure, PagedResult<BottleEvent>>> getEvents({
    int      page,
    int      size,
    DateTime? from,
    DateTime? to,
    int?     operation,
  });
}
