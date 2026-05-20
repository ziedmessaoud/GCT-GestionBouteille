import 'package:dartz/dartz.dart';
import '../../../../core/errors/failure.dart';
import '../entities/bottle.dart';
import '../entities/paged_result.dart';

abstract class IBottlesRepository {
  Future<Either<Failure, PagedResult<Bottle>>> getBottles({
    int     page,
    int     size,
    String? filter,
    int?    type,
    String? manufacturer,
  });

  Future<Either<Failure, Bottle?>> getBottleByUid(int uid);

  Future<Either<Failure, List<BottleEvent>>> getHistory(int uid, {int? operation});
}
