import 'package:flutter_riverpod/flutter_riverpod.dart';
import '../../data/datasources/bottles_remote_datasource.dart';
import '../../data/repositories/bottles_repository_impl.dart';
import '../../domain/entities/bottle.dart';
import '../../domain/repositories/i_bottles_repository.dart';

// ── DI ────────────────────────────────────────────────────────────────────────

final bottlesRemoteProvider =
    Provider<BottlesRemoteDatasource>((ref) => BottlesRemoteDatasource());

final bottlesRepositoryProvider = Provider<IBottlesRepository>((ref) =>
    BottlesRepositoryImpl(ref.read(bottlesRemoteProvider)));

// ── State ─────────────────────────────────────────────────────────────────────

class BottlesState {
  final List<Bottle> items;
  final int          page;
  final int          totalCount;
  final bool         isLoadingMore;
  final bool         hasError;
  final String?      errorMessage;
  final String       filter;

  const BottlesState({
    this.items        = const [],
    this.page         = 0,
    this.totalCount   = 0,
    this.isLoadingMore = false,
    this.hasError     = false,
    this.errorMessage,
    this.filter       = '',
  });

  bool get hasNextPage => items.length < totalCount;

  BottlesState copyWith({
    List<Bottle>? items,
    int?          page,
    int?          totalCount,
    bool?         isLoadingMore,
    bool?         hasError,
    String?       errorMessage,
    String?       filter,
  }) => BottlesState(
    items:         items         ?? this.items,
    page:          page          ?? this.page,
    totalCount:    totalCount    ?? this.totalCount,
    isLoadingMore: isLoadingMore ?? this.isLoadingMore,
    hasError:      hasError      ?? this.hasError,
    errorMessage:  errorMessage  ?? this.errorMessage,
    filter:        filter        ?? this.filter,
  );
}

// ── Notifier ──────────────────────────────────────────────────────────────────

class BottlesNotifier extends StateNotifier<BottlesState> {
  final IBottlesRepository _repo;
  BottlesNotifier(this._repo) : super(const BottlesState());

  Future<void> load({bool refresh = false}) async {
    if (state.isLoadingMore) return;

    final nextPage = refresh ? 0 : state.page;
    state = state.copyWith(isLoadingMore: true, hasError: false);

    final result = await _repo.getBottles(
      page:   nextPage,
      size:   20,
      filter: state.filter.isEmpty ? null : state.filter,
    );

    result.fold(
      (failure) => state = state.copyWith(
        isLoadingMore: false,
        hasError:      true,
        errorMessage:  failure.message,
      ),
      (paged) => state = state.copyWith(
        items:         refresh ? paged.items : [...state.items, ...paged.items],
        page:          paged.hasNextPage ? nextPage + 1 : nextPage,
        totalCount:    paged.totalCount,
        isLoadingMore: false,
      ),
    );
  }

  void setFilter(String filter) {
    state = BottlesState(filter: filter);
    load(refresh: true);
  }
}

final bottlesProvider =
    StateNotifierProvider.autoDispose<BottlesNotifier, BottlesState>((ref) {
  final notifier = BottlesNotifier(ref.read(bottlesRepositoryProvider));
  notifier.load();
  return notifier;
});

// ── Single bottle detail ──────────────────────────────────────────────────────

final bottleDetailProvider =
    FutureProvider.autoDispose.family<Bottle?, int>((ref, uid) async {
  final repo   = ref.read(bottlesRepositoryProvider);
  final result = await repo.getBottleByUid(uid);
  return result.fold((f) => throw Exception(f.message), (b) => b);
});

final bottleHistoryProvider =
    FutureProvider.autoDispose.family<List<BottleEvent>, int>((ref, uid) async {
  final repo   = ref.read(bottlesRepositoryProvider);
  final result = await repo.getHistory(uid);
  return result.fold((f) => throw Exception(f.message), (h) => h);
});
