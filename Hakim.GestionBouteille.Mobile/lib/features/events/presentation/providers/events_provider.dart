import 'package:flutter_riverpod/flutter_riverpod.dart';
import '../../data/datasources/events_remote_datasource.dart';
import '../../data/repositories/events_repository_impl.dart';
import '../../domain/entities/event.dart';
import '../../domain/repositories/i_events_repository.dart';

// ── DI ────────────────────────────────────────────────────────────────────────

final eventsRemoteProvider =
    Provider<EventsRemoteDatasource>((ref) => EventsRemoteDatasource());

final eventsRepositoryProvider = Provider<IEventsRepository>((ref) =>
    EventsRepositoryImpl(ref.read(eventsRemoteProvider)));

// ── State ─────────────────────────────────────────────────────────────────────

class EventsState {
  final List<BottleEvent> items;
  final int               page;
  final int               totalCount;
  final bool              isLoadingMore;
  final bool              hasError;
  final String?           errorMessage;
  final int?              operationFilter;

  const EventsState({
    this.items           = const [],
    this.page            = 0,
    this.totalCount      = 0,
    this.isLoadingMore   = false,
    this.hasError        = false,
    this.errorMessage,
    this.operationFilter,
  });

  bool get hasNextPage => items.length < totalCount;

  EventsState copyWith({
    List<BottleEvent>? items,
    int?               page,
    int?               totalCount,
    bool?              isLoadingMore,
    bool?              hasError,
    String?            errorMessage,
    int?               operationFilter,
  }) => EventsState(
    items:           items           ?? this.items,
    page:            page            ?? this.page,
    totalCount:      totalCount      ?? this.totalCount,
    isLoadingMore:   isLoadingMore   ?? this.isLoadingMore,
    hasError:        hasError        ?? this.hasError,
    errorMessage:    errorMessage    ?? this.errorMessage,
    operationFilter: operationFilter ?? this.operationFilter,
  );
}

class EventsNotifier extends StateNotifier<EventsState> {
  final IEventsRepository _repo;
  EventsNotifier(this._repo) : super(const EventsState()) {
    load();
  }

  Future<void> load({bool refresh = false}) async {
    if (state.isLoadingMore) return;
    final nextPage = refresh ? 0 : state.page;
    state = state.copyWith(isLoadingMore: true, hasError: false);

    final result = await _repo.getEvents(
      page:      nextPage,
      size:      20,
      operation: state.operationFilter,
    );

    result.fold(
      (f) => state = state.copyWith(
        isLoadingMore: false,
        hasError:      true,
        errorMessage:  f.message,
      ),
      (paged) => state = state.copyWith(
        items:         refresh ? paged.items : [...state.items, ...paged.items],
        page:          paged.hasNextPage ? nextPage + 1 : nextPage,
        totalCount:    paged.totalCount,
        isLoadingMore: false,
      ),
    );
  }

  void filterByOperation(int? operation) {
    state = EventsState(operationFilter: operation);
    load(refresh: true);
  }
}

final eventsProvider =
    StateNotifierProvider.autoDispose<EventsNotifier, EventsState>((ref) {
  return EventsNotifier(ref.read(eventsRepositoryProvider));
});
