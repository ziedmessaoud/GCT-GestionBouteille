import 'package:dartz/dartz.dart';
import '../../../../core/errors/app_exception.dart';
import '../../../../core/errors/failure.dart';
import '../../domain/entities/terminal.dart';
import '../../domain/repositories/i_terminals_repository.dart';
import '../datasources/terminals_remote_datasource.dart';

class TerminalsRepositoryImpl implements ITerminalsRepository {
  final TerminalsRemoteDatasource _remote;
  TerminalsRepositoryImpl(this._remote);

  @override
  Future<Either<Failure, List<Terminal>>> getTerminals() async {
    try {
      final dtos = await _remote.getTerminals();
      return Right(dtos.map((d) => d.toDomain()).toList());
    } on ServerException catch (e) {
      return Left(ServerFailure(e.message));
    } catch (_) {
      return Left(const ServerFailure('Erreur inattendue'));
    }
  }
}
