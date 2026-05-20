import 'package:dartz/dartz.dart';
import '../../../../core/errors/app_exception.dart';
import '../../../../core/errors/failure.dart';
import '../../domain/entities/stats.dart';
import '../../domain/repositories/i_statistics_repository.dart';
import '../datasources/statistics_remote_datasource.dart';

class StatisticsRepositoryImpl implements IStatisticsRepository {
  final StatisticsRemoteDatasource _remote;
  StatisticsRepositoryImpl(this._remote);

  @override
  Future<Either<Failure, StatsSummary>> getSummary() async {
    try {
      return Right(await _remote.getSummary());
    } on ServerException catch (e) {
      return Left(ServerFailure(e.message));
    } catch (_) {
      return Left(const ServerFailure('Erreur inattendue'));
    }
  }

  @override
  Future<Either<Failure, List<StatsByOperation>>> getByOperation({
    DateTime? from, DateTime? to,
  }) async {
    try {
      return Right(await _remote.getByOperation(from: from, to: to));
    } on ServerException catch (e) {
      return Left(ServerFailure(e.message));
    } catch (_) {
      return Left(const ServerFailure('Erreur inattendue'));
    }
  }

  @override
  Future<Either<Failure, List<StatsByPeriod>>> getByPeriod({
    DateTime? from, DateTime? to, String groupBy = 'day',
  }) async {
    try {
      return Right(await _remote.getByPeriod(from: from, to: to, groupBy: groupBy));
    } on ServerException catch (e) {
      return Left(ServerFailure(e.message));
    } catch (_) {
      return Left(const ServerFailure('Erreur inattendue'));
    }
  }
}
