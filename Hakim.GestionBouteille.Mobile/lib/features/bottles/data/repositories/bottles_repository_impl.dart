import 'package:dartz/dartz.dart';
import '../../../../core/errors/app_exception.dart';
import '../../../../core/errors/failure.dart';
import '../../domain/entities/bottle.dart';
import '../../domain/entities/paged_result.dart';
import '../../domain/repositories/i_bottles_repository.dart';
import '../datasources/bottles_remote_datasource.dart';
import '../models/bottle_dto.dart';

class BottlesRepositoryImpl implements IBottlesRepository {
  final BottlesRemoteDatasource _remote;
  BottlesRepositoryImpl(this._remote);

  @override
  Future<Either<Failure, PagedResult<Bottle>>> getBottles({
    int page = 0, int size = 20,
    String? filter, int? type, String? manufacturer,
  }) async {
    try {
      final data = await _remote.getBottles(
        page: page, size: size,
        filter: filter, type: type, manufacturer: manufacturer,
      );
      final items = (data['items'] as List)
          .cast<Map<String, dynamic>>()
          .map((j) => BottleDto.fromJson(j).toDomain())
          .toList();
      return Right(PagedResult<Bottle>(
        items:      items,
        page:       data['page']       as int,
        pageSize:   data['pageSize']   as int,
        totalCount: data['totalCount'] as int,
      ));
    } on ServerException catch (e) {
      return Left(ServerFailure(e.message));
    } catch (_) {
      return Left(const ServerFailure('Erreur inattendue'));
    }
  }

  @override
  Future<Either<Failure, Bottle?>> getBottleByUid(int uid) async {
    try {
      final dto = await _remote.getBottleByUid(uid);
      return Right(dto?.toDomain());
    } on ServerException catch (e) {
      return Left(ServerFailure(e.message));
    } catch (_) {
      return Left(const ServerFailure('Erreur inattendue'));
    }
  }

  @override
  Future<Either<Failure, List<BottleEvent>>> getHistory(int uid, {int? operation}) async {
    try {
      final dtos = await _remote.getHistory(uid, operation: operation);
      return Right(dtos.map((d) => d.toDomain()).toList());
    } on ServerException catch (e) {
      return Left(ServerFailure(e.message));
    } catch (_) {
      return Left(const ServerFailure('Erreur inattendue'));
    }
  }
}
