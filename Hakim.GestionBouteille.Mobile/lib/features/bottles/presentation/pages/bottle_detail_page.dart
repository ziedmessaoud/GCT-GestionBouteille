import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:intl/intl.dart';
import '../../../../shared/presentation/atoms/app_loader.dart';
import '../../../../shared/presentation/atoms/app_text.dart';
import '../../../../shared/presentation/molecules/empty_state.dart';
import '../../../../shared/presentation/molecules/operation_tag.dart';
import '../../../../core/constants/app_colors.dart';
import '../../../../core/constants/app_spacing.dart';
import '../organisms/bottle_detail_card.dart';
import '../providers/bottles_provider.dart';
import '../../domain/entities/bottle.dart';

class BottleDetailPage extends ConsumerStatefulWidget {
  final int    uid;
  final Bottle? cached; // passed via go_router extra for instant display

  const BottleDetailPage({super.key, required this.uid, this.cached});

  @override
  ConsumerState<BottleDetailPage> createState() => _BottleDetailPageState();
}

class _BottleDetailPageState extends ConsumerState<BottleDetailPage>
    with SingleTickerProviderStateMixin {
  late TabController _tabs;

  @override
  void initState() {
    super.initState();
    _tabs = TabController(length: 2, vsync: this);
  }

  @override
  void dispose() {
    _tabs.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    final detailAsync  = ref.watch(bottleDetailProvider(widget.uid));
    final historyAsync = ref.watch(bottleHistoryProvider(widget.uid));

    return Scaffold(
      appBar: AppBar(
        title: Text('Bouteille ${widget.uid.toRadixString(16).toUpperCase()}'),
        bottom: TabBar(
          controller: _tabs,
          tabs: const [
            Tab(text: 'Détails'),
            Tab(text: 'Historique'),
          ],
        ),
      ),
      body: TabBarView(
        controller: _tabs,
        children: [
          // ── Tab 1: Details ─────────────────────────────────────────────────
          detailAsync.when(
            loading: () => widget.cached != null
                ? _detailContent(widget.cached!)
                : const Center(child: AppLoader()),
            error: (e, _) => EmptyState(
              icon:     Icons.error_outline,
              title:    'Erreur',
              subtitle: e.toString().replaceAll('Exception: ', ''),
            ),
            data: (bottle) => bottle == null
                ? const EmptyState(
                    icon:  Icons.search_off,
                    title: 'Bouteille introuvable',
                  )
                : _detailContent(bottle),
          ),

          // ── Tab 2: History ─────────────────────────────────────────────────
          historyAsync.when(
            loading: () => const Center(child: AppLoader()),
            error:   (e, _) => EmptyState(
              icon:     Icons.error_outline,
              title:    'Erreur',
              subtitle: e.toString().replaceAll('Exception: ', ''),
            ),
            data: (events) => events.isEmpty
                ? const EmptyState(
                    icon:  Icons.history,
                    title: 'Aucun historique',
                  )
                : ListView.builder(
                    padding: const EdgeInsets.all(AppSpacing.md),
                    itemCount: events.length,
                    itemBuilder: (ctx, i) => _HistoryTile(event: events[i]),
                  ),
          ),
        ],
      ),
    );
  }

  Widget _detailContent(Bottle bottle) {
    return SingleChildScrollView(
      padding: const EdgeInsets.all(AppSpacing.md),
      child: BottleDetailCard(bottle: bottle),
    );
  }
}

class _HistoryTile extends StatelessWidget {
  final dynamic event;
  const _HistoryTile({required this.event});

  @override
  Widget build(BuildContext context) {
    return Container(
      margin: const EdgeInsets.only(bottom: AppSpacing.sm),
      padding: const EdgeInsets.all(AppSpacing.md),
      decoration: BoxDecoration(
        color:        Theme.of(context).cardColor,
        borderRadius: BorderRadius.circular(AppSpacing.radiusMd),
        border:       Border.all(color: AppColors.of(context).border, width: 0.8),
      ),
      child: Row(
        children: [
          OperationTag(command: event.command),
          const SizedBox(width: AppSpacing.sm),
          Expanded(
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                AppText(
                  DateFormat('dd/MM/yyyy HH:mm').format(event.currentDate.toLocal()),
                  variant: TextVariant.label,
                ),
                if (event.site != null)
                  AppText(event.site!, variant: TextVariant.caption),
              ],
            ),
          ),
          if (event.weight != null)
            AppText('${event.weight} kg', variant: TextVariant.caption),
        ],
      ),
    );
  }
}
