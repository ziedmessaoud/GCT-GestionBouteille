import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import '../../../../shared/presentation/atoms/app_loader.dart';
import '../../../../shared/presentation/atoms/app_text.dart';
import '../../../../shared/presentation/molecules/empty_state.dart';
import '../../../../shared/presentation/templates/main_template.dart';
import '../../../../core/constants/app_colors.dart';
import '../../../../core/constants/app_spacing.dart';
import '../organisms/event_list_item.dart';
import '../providers/events_provider.dart';

class EventsPage extends ConsumerWidget {
  final int            navIndex;
  final ValueChanged<int> onNavChanged;

  const EventsPage({
    super.key,
    required this.navIndex,
    required this.onNavChanged,
  });

  static const _operations = [
    (label: 'Tous',        value: null),
    (label: 'Remplissage', value: 1),
    (label: 'Contrôle',   value: 2),
    (label: 'Maintenance', value: 3),
    (label: 'Rejet',       value: 4),
    (label: 'Transfert',   value: 5),
  ];

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final state = ref.watch(eventsProvider);

    return MainTemplate(
      title:           'Événements',
      currentNavIndex: navIndex,
      onNavChanged:    onNavChanged,
      body: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          // Filter chips
          SizedBox(
            height: 46,
            child: ListView(
              scrollDirection: Axis.horizontal,
              padding: const EdgeInsets.symmetric(
                  horizontal: AppSpacing.md, vertical: 6),
              children: _operations.map((op) {
                final selected = state.operationFilter == op.value;
                return Padding(
                  padding: const EdgeInsets.only(right: AppSpacing.sm),
                  child: FilterChip(
                    label:            Text(op.label),
                    selected:         selected,
                    onSelected:       (_) => ref
                        .read(eventsProvider.notifier)
                        .filterByOperation(op.value),
                    backgroundColor:  Colors.transparent,
                    selectedColor:    AppColors.of(context).primary.withOpacity(0.12),
                    checkmarkColor:   AppColors.of(context).primary,
                    labelStyle: TextStyle(
                      color: selected ? AppColors.of(context).primary : AppColors.of(context).textSecondary,
                      fontSize: 12,
                      fontWeight: selected ? FontWeight.w600 : FontWeight.normal,
                    ),
                    side: BorderSide(
                      color: selected ? AppColors.of(context).primary : AppColors.of(context).border,
                    ),
                  ),
                );
              }).toList(),
            ),
          ),

          // Count
          if (state.totalCount > 0)
            Padding(
              padding: const EdgeInsets.fromLTRB(
                  AppSpacing.md, 0, AppSpacing.md, AppSpacing.sm),
              child: AppText(
                '${state.totalCount} événement(s)',
                variant: TextVariant.caption,
                color:   AppColors.of(context).textSecondary,
              ),
            ),

          // List
          Expanded(
            child: state.hasError && state.items.isEmpty
                ? EmptyState(
                    icon:        Icons.error_outline,
                    title:       'Erreur',
                    subtitle:    state.errorMessage,
                    actionLabel: 'Réessayer',
                    onAction:    () =>
                        ref.read(eventsProvider.notifier).load(refresh: true),
                  )
                : state.items.isEmpty && !state.isLoadingMore
                    ? const EmptyState(
                        icon:  Icons.bolt_outlined,
                        title: 'Aucun événement',
                      )
                    : NotificationListener<ScrollNotification>(
                        onNotification: (notif) {
                          if (notif.metrics.pixels >=
                                  notif.metrics.maxScrollExtent - 200 &&
                              state.hasNextPage &&
                              !state.isLoadingMore) {
                            ref.read(eventsProvider.notifier).load();
                          }
                          return false;
                        },
                        child: RefreshIndicator(
                          onRefresh: () =>
                              ref.read(eventsProvider.notifier).load(refresh: true),
                          child: ListView.builder(
                            padding: const EdgeInsets.fromLTRB(
                                AppSpacing.md, AppSpacing.sm, AppSpacing.md, 80),
                            itemCount: state.items.length +
                                (state.isLoadingMore ? 1 : 0),
                            itemBuilder: (ctx, i) {
                              if (i == state.items.length) {
                                return const Center(
                                  child: Padding(
                                    padding: EdgeInsets.all(AppSpacing.md),
                                    child: AppLoader(size: 24),
                                  ),
                                );
                              }
                              return EventListItem(
                                event: state.items[i],
                                onTap: () => context.push(
                                    '/bottles/${state.items[i].uid}'),
                              );
                            },
                          ),
                        ),
                      ),
          ),
        ],
      ),
    );
  }
}
