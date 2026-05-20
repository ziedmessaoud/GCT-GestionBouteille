import 'dart:math' show max;
import 'dart:ui' as ui;

import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import 'package:intl/intl.dart';

import '../../../../core/constants/app_colors.dart';
import '../../../../core/constants/app_spacing.dart';
import '../../../../features/auth/presentation/providers/auth_provider.dart';
import '../../../../presentation/widgets/organisms/bottom_nav_bar.dart';
import '../../../../shared/presentation/molecules/stat_card.dart';
import '../../domain/entities/dashboard_summary.dart';
import '../providers/dashboard_provider.dart';

// ── Page ──────────────────────────────────────────────────────────────────────

class DashboardPage extends ConsumerWidget {
  final int               navIndex;
  final ValueChanged<int> onNavChanged;

  const DashboardPage({
    super.key,
    required this.navIndex,
    required this.onNavChanged,
  });

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final summaryAsync = ref.watch(dashboardProvider);
    final authState    = ref.watch(authProvider);
    final user         = authState is AuthAuthenticated ? authState.user : null;
    final initials     = (user?.username.isNotEmpty ?? false)
        ? user!.username[0].toUpperCase()
        : '?';

    return Scaffold(
      backgroundColor: Theme.of(context).scaffoldBackgroundColor,
      appBar: _DashboardAppBar(
        initials: initials,
        onRefresh: () => ref.invalidate(dashboardProvider),
        onAvatarTap: () => context.push('/profile'),
      ),
      bottomNavigationBar: BottomNavBar(
        currentIndex: navIndex,
        onTap:        onNavChanged,
      ),
      body: summaryAsync.when(
        loading: () => const _DashboardLoading(),
        error: (e, _) => _DashboardError(
          message:   e.toString().replaceAll('Exception: ', ''),
          onRetry:   () => ref.invalidate(dashboardProvider),
        ),
        data: (summary) => RefreshIndicator(
          onRefresh:   () async => ref.invalidate(dashboardProvider),
          color:       AppColors.of(context).primary,
          child: ListView(
            padding: const EdgeInsets.only(
              top:    AppSpacing.md,
              left:   AppSpacing.md,
              right:  AppSpacing.md,
              bottom: 80,
            ),
            children: [
              // ── 2×2 Stats grid ─────────────────────────────────────────
              _StatsGrid(summary: summary),
              const SizedBox(height: AppSpacing.lg),

              // ── Weekly activity ────────────────────────────────────────
              const _SectionHeader(title: 'Activité hebdomadaire'),
              const SizedBox(height: AppSpacing.sm),
              _WeeklyChart(
                counts:   _weeklyFromSummary(summary),
                todayIdx: DateTime.now().weekday - 1,
              ),
              const SizedBox(height: AppSpacing.lg),

              // ── Recent events ──────────────────────────────────────────
              _SectionHeader(
                title:       'Événements récents',
                action:      'Voir tout',
                onAction:    () => onNavChanged(2),
              ),
              const SizedBox(height: AppSpacing.xs),
              _RecentEventsList(events: summary.recentEvents),
            ],
          ),
        ),
      ),
    );
  }

  /// Groups recentEvents into 7 day-of-week buckets for the current ISO week.
  /// Today's slot is always overridden with the accurate server value.
  static List<int> _weeklyFromSummary(DashboardSummary s) {
    final now       = DateTime.now();
    final weekStart = DateTime(
      now.year, now.month, now.day,
    ).subtract(Duration(days: now.weekday - 1)); // Monday 00:00

    final counts = List.filled(7, 0);
    for (final e in s.recentEvents) {
      final d    = e.currentDate.toLocal();
      final day  = DateTime(d.year, d.month, d.day);
      final diff = day.difference(weekStart).inDays;
      if (diff >= 0 && diff < 7) counts[diff]++;
    }
    counts[now.weekday - 1] = s.eventsToday; // accurate today count
    return counts;
  }
}

// ── AppBar ────────────────────────────────────────────────────────────────────

class _DashboardAppBar extends StatelessWidget
    implements PreferredSizeWidget {
  final String       initials;
  final VoidCallback onRefresh;
  final VoidCallback onAvatarTap;

  const _DashboardAppBar({
    required this.initials,
    required this.onRefresh,
    required this.onAvatarTap,
  });

  @override
  Size get preferredSize => const Size.fromHeight(kToolbarHeight);

  String _greeting() {
    final h = DateTime.now().hour;
    if (h < 12) return 'Bonjour';
    if (h < 18) return 'Bon après-midi';
    return 'Bonsoir';
  }

  @override
  Widget build(BuildContext context) {
    final c = AppColors.of(context);
    return AppBar(
      backgroundColor:        Theme.of(context).scaffoldBackgroundColor,
      surfaceTintColor:       Colors.transparent,
      elevation:              0,
      scrolledUnderElevation: 0,
      automaticallyImplyLeading: false,
      title: Row(
        children: [
          // Brand mark — HakimTechnologie logo
          ClipRRect(
            borderRadius: BorderRadius.circular(6),
            child: Image.asset(
              'assets/images/hakim_logo.png',
              width:  38,
              height: 38,
              fit: BoxFit.contain,
            ),
          ),
          const SizedBox(width: 10),
          Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            mainAxisSize: MainAxisSize.min,
            children: [
              Text(
                'GCT Solution',
                style: TextStyle(
                  fontSize:   16,
                  fontWeight: FontWeight.w700,
                  color:      c.textPrimary,
                  letterSpacing: -0.3,
                ),
              ),
              Text(
                _greeting(),
                style: TextStyle(
                  fontSize: 11,
                  color:    c.textSecondary,
                  height:   1.2,
                ),
              ),
            ],
          ),
        ],
      ),
      actions: [
        // Refresh
        IconButton(
          icon:    Icon(Icons.refresh_outlined, color: c.textSecondary, size: 20),
          tooltip: 'Actualiser',
          onPressed: onRefresh,
        ),
        // Avatar
        Padding(
          padding: const EdgeInsets.only(right: AppSpacing.sm),
          child: GestureDetector(
            onTap: onAvatarTap,
            child: CircleAvatar(
              radius:          18,
              backgroundColor: c.primary.withOpacity(0.14),
              child: Text(
                initials,
                style: TextStyle(
                  fontSize:   13,
                  fontWeight: FontWeight.w700,
                  color:      c.primary,
                ),
              ),
            ),
          ),
        ),
      ],
      bottom: PreferredSize(
        preferredSize: const Size.fromHeight(0.5),
        child: Container(height: 0.5, color: AppColors.of(context).border),
      ),
    );
  }
}


// ── Stats 2×2 grid ────────────────────────────────────────────────────────────

class _StatsGrid extends StatelessWidget {
  final DashboardSummary summary;
  const _StatsGrid({required this.summary});

  @override
  Widget build(BuildContext context) {
    final c = AppColors.of(context);
    return GridView.count(
      crossAxisCount:   2,
      crossAxisSpacing: AppSpacing.sm,
      mainAxisSpacing:  AppSpacing.sm,
      childAspectRatio: 1.45,
      shrinkWrap:       true,
      physics:          const NeverScrollableScrollPhysics(),
      children: [
        StatCard(
          title:     'Bouteilles',
          value:     summary.totalBottles.toString(),
          icon:      Icons.propane_tank_outlined,
          iconColor: c.primary,
          subtitle:  'Total enregistrées',
        ),
        StatCard(
          title:     "Aujourd'hui",
          value:     summary.eventsToday.toString(),
          icon:      Icons.bolt_outlined,
          iconColor: c.secondary,
          subtitle:  'Événements',
        ),
        StatCard(
          title:     'Ce mois',
          value:     summary.eventsThisMonth.toString(),
          icon:      Icons.calendar_month_outlined,
          iconColor: c.purple,
          subtitle:  'Événements',
        ),
        StatCard(
          title:     'Terminaux',
          value:     summary.totalTerminals.toString(),
          icon:      Icons.router_outlined,
          iconColor: c.success,
          subtitle:  'Actifs',
        ),
      ],
    );
  }
}

// ── Section header ────────────────────────────────────────────────────────────

class _SectionHeader extends StatelessWidget {
  final String       title;
  final String?      action;
  final VoidCallback? onAction;
  const _SectionHeader({required this.title, this.action, this.onAction});

  @override
  Widget build(BuildContext context) {
    final c = AppColors.of(context);
    return Row(
      crossAxisAlignment: CrossAxisAlignment.center,
      children: [
        // Accent dot
        Container(
          width:  3,
          height: 14,
          decoration: BoxDecoration(
            color:        c.primary,
            borderRadius: BorderRadius.circular(2),
          ),
        ),
        const SizedBox(width: 8),
        Text(
          title,
          style: TextStyle(
            fontSize:   13,
            fontWeight: FontWeight.w600,
            color:      c.textPrimary,
            letterSpacing: -0.1,
          ),
        ),
        const Spacer(),
        if (action != null)
          GestureDetector(
            onTap: onAction,
            child: Container(
              padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 4),
              decoration: BoxDecoration(
                color:        c.primary.withOpacity(0.08),
                borderRadius: BorderRadius.circular(20),
              ),
              child: Text(
                action!,
                style: TextStyle(
                  fontSize:   11,
                  fontWeight: FontWeight.w600,
                  color:      c.primary,
                ),
              ),
            ),
          ),
      ],
    );
  }
}

// ── Weekly bar chart ──────────────────────────────────────────────────────────

class _WeeklyChart extends StatelessWidget {
  final List<int> counts;
  final int       todayIdx; // 0 = Monday, 6 = Sunday

  const _WeeklyChart({required this.counts, required this.todayIdx});

  @override
  Widget build(BuildContext context) {
    final c = AppColors.of(context);
    return Container(
      padding: const EdgeInsets.fromLTRB(
          AppSpacing.sm, AppSpacing.md, AppSpacing.sm, AppSpacing.sm),
      decoration: BoxDecoration(
        color:        Theme.of(context).colorScheme.surface,
        borderRadius: BorderRadius.circular(AppSpacing.radiusMd),
        border:       Border.all(color: c.border, width: 0.5),
      ),
      child: SizedBox(
        height: 110,
        child: CustomPaint(
          painter: _WeeklyBarPainter(
            counts:         counts,
            todayIdx:       todayIdx,
            accentColor:    c.primary,
            defaultColor:   c.surfaceElevated,
            textMuted:      c.textSecondary,
            accentTextColor: c.badgeBlueText,
          ),
          size: Size.infinite,
        ),
      ),
    );
  }
}

class _WeeklyBarPainter extends CustomPainter {
  final List<int> counts;
  final int       todayIdx;
  final Color     accentColor;
  final Color     defaultColor;
  final Color     textMuted;
  final Color     accentTextColor;

  static const _days = ['L', 'M', 'M', 'J', 'V', 'S', 'D'];
  static const _countLabelH = 16.0;
  static const _dayLabelH   = 18.0;
  static const _barRadius   = 4.0;

  const _WeeklyBarPainter({
    required this.counts,
    required this.todayIdx,
    required this.accentColor,
    required this.defaultColor,
    required this.textMuted,
    required this.accentTextColor,
  });

  @override
  void paint(Canvas canvas, Size size) {
    final maxVal      = counts.isEmpty ? 1 : counts.reduce(max).clamp(1, 999999);
    final barAreaH    = size.height - _countLabelH - _dayLabelH;
    final slotW       = size.width / 7;
    const gapFraction = 0.45;
    final barW        = slotW * (1 - gapFraction);
    final barPaint    = Paint();

    for (int i = 0; i < 7; i++) {
      final count    = i < counts.length ? counts[i] : 0;
      final isToday  = i == todayIdx;
      final barH     = (count / maxVal) * barAreaH;
      final cx       = slotW * i + slotW / 2;
      final left     = cx - barW / 2;
      final right    = cx + barW / 2;
      final barTop   = _countLabelH + (barAreaH - barH);
      final barBot   = _countLabelH + barAreaH;

      // Bar
      barPaint.color = isToday ? accentColor : defaultColor;
      if (barH > 0) {
        final rRect = RRect.fromLTRBAndCorners(
          left, barTop, right, barBot,
          topLeft:  const Radius.circular(_barRadius),
          topRight: const Radius.circular(_barRadius),
        );
        canvas.drawRRect(rRect, barPaint);
      } else {
        // Draw a minimal indicator so empty bars are visible
        barPaint.color = defaultColor;
        canvas.drawRRect(
          RRect.fromLTRBAndCorners(
            left, barBot - 3, right, barBot,
            topLeft:  const Radius.circular(_barRadius),
            topRight: const Radius.circular(_barRadius),
          ),
          barPaint,
        );
      }

      // Count label above bar
      if (count > 0) {
        _drawText(
          canvas,
          count.toString(),
          Offset(cx, barTop - 14),
          fontSize:   10,
          color:      isToday ? accentTextColor : textMuted,
          fontWeight: isToday ? FontWeight.w600 : FontWeight.w400,
          center:     true,
        );
      }

      // Day label below bar
      _drawText(
        canvas,
        _days[i],
        Offset(cx, barBot + 4),
        fontSize:   10,
        color:      isToday ? accentColor : textMuted,
        fontWeight: isToday ? FontWeight.w600 : FontWeight.w400,
        center:     true,
      );
    }
  }

  void _drawText(
    Canvas canvas,
    String text,
    Offset origin, {
    required double fontSize,
    required Color  color,
    required FontWeight fontWeight,
    bool center = false,
  }) {
    final tp = TextPainter(
      text: TextSpan(
        text: text,
        style: TextStyle(fontSize: fontSize, color: color, fontWeight: fontWeight),
      ),
      textDirection: ui.TextDirection.ltr,
    )..layout();
    final offset = center
        ? Offset(origin.dx - tp.width / 2, origin.dy)
        : origin;
    tp.paint(canvas, offset);
  }

  @override
  bool shouldRepaint(_WeeklyBarPainter old) =>
      counts    != old.counts    ||
      todayIdx  != old.todayIdx  ||
      accentColor != old.accentColor ||
      defaultColor != old.defaultColor;
}

// ── Recent events list ────────────────────────────────────────────────────────

class _RecentEventsList extends StatelessWidget {
  final List<RecentEvent> events;
  const _RecentEventsList({required this.events});

  @override
  Widget build(BuildContext context) {
    if (events.isEmpty) {
      final c = AppColors.of(context);
      return Padding(
        padding: const EdgeInsets.symmetric(vertical: AppSpacing.lg),
        child: Center(
          child: Text(
            'Aucun événement récent',
            style: TextStyle(fontSize: 13, color: c.textSecondary),
          ),
        ),
      );
    }

    final shown = events.take(10).toList();
    return Column(
      children: shown
          .map((e) => _RecentEventTile(event: e))
          .toList(),
    );
  }
}

/// Renders a [RecentEvent] with the same design as EventListItem:
/// dot + UID/site + badge/time + top-border separator.
class _RecentEventTile extends StatefulWidget {
  final RecentEvent event;
  const _RecentEventTile({required this.event});

  @override
  State<_RecentEventTile> createState() => _RecentEventTileState();
}

class _RecentEventTileState extends State<_RecentEventTile> {
  bool _pressed = false;

  Color _accent(AppColors c) => switch (widget.event.command) {
    1 => c.primary,
    2 => c.secondary,
    3 => c.warning,
    4 => c.error,
    5 => c.purple,
    _ => c.textSecondary,
  };

  IconData _operationIcon() => switch (widget.event.command) {
    1 => Icons.local_gas_station_outlined,
    2 => Icons.verified_outlined,
    3 => Icons.build_outlined,
    4 => Icons.cancel_outlined,
    5 => Icons.swap_horiz_outlined,
    _ => Icons.bolt_outlined,
  };

  @override
  Widget build(BuildContext context) {
    final c      = AppColors.of(context);
    final accent = _accent(c);

    return AnimatedScale(
      scale:    _pressed ? 0.98 : 1.0,
      duration: const Duration(milliseconds: 100),
      curve:    Curves.easeOut,
      child: GestureDetector(
        onTap:       () {/* no detail route from dashboard */},
        onTapDown:   (_) => setState(() => _pressed = true),
        onTapUp:     (_) => setState(() => _pressed = false),
        onTapCancel: ()  => setState(() => _pressed = false),
        child: Container(
          margin:       const EdgeInsets.only(bottom: AppSpacing.sm),
          clipBehavior: Clip.antiAlias,
          decoration: BoxDecoration(
            color:        Theme.of(context).colorScheme.surface,
            borderRadius: BorderRadius.circular(AppSpacing.radiusMd),
            border:       Border.all(color: c.border, width: 0.8),
          ),
          child: Stack(
            children: [
              Positioned(
                left: 0, top: 0, bottom: 0,
                child: Container(width: 3, color: accent),
              ),
              Padding(
                padding: const EdgeInsets.fromLTRB(
                  AppSpacing.md + 3,
                  AppSpacing.sm + AppSpacing.xs,
                  AppSpacing.md,
                  AppSpacing.sm + AppSpacing.xs,
                ),
                child: Row(
            crossAxisAlignment: CrossAxisAlignment.center,
            children: [
              // Operation icon badge
              Container(
                width:  34,
                height: 34,
                decoration: BoxDecoration(
                  color:        accent.withOpacity(0.10),
                  borderRadius: BorderRadius.circular(AppSpacing.radiusSm),
                ),
                child: Icon(_operationIcon(), color: accent, size: 16),
              ),
              const SizedBox(width: AppSpacing.md),

              // UID + terminal
              Expanded(
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  mainAxisSize: MainAxisSize.min,
                  children: [
                    Text(
                      'UID: ${widget.event.uid.toRadixString(16).toUpperCase().padLeft(8, '0')}',
                      style: TextStyle(
                        fontSize:   13,
                        fontWeight: FontWeight.w600,
                        color:      c.textPrimary,
                        height:     1.3,
                      ),
                    ),
                    const SizedBox(height: 2),
                    Text(
                      widget.event.site ?? '—',
                      style: TextStyle(
                        fontSize: 11,
                        color:    c.textSecondary,
                        height:   1.3,
                      ),
                      maxLines: 1,
                      overflow: TextOverflow.ellipsis,
                    ),
                  ],
                ),
              ),
              const SizedBox(width: AppSpacing.sm),

              // Badge + time
              Column(
                crossAxisAlignment: CrossAxisAlignment.end,
                mainAxisSize: MainAxisSize.min,
                children: [
                  Container(
                    padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 3),
                    decoration: BoxDecoration(
                      color:        accent.withOpacity(0.10),
                      borderRadius: BorderRadius.circular(20),
                    ),
                    child: Text(
                      widget.event.operation,
                      style: TextStyle(
                        fontSize:   11,
                        fontWeight: FontWeight.w600,
                        color:      c.badgeTextFor(accent),
                        height:     1.2,
                      ),
                    ),
                  ),
                  const SizedBox(height: 4),
                  Text(
                    DateFormat('HH:mm').format(
                        widget.event.currentDate.toLocal()),
                    style: TextStyle(
                      fontSize: 11,
                      color:    c.textSecondary,
                      height:   1.3,
                    ),
                  ),
                ],
              ),
            ],          // Row.children
          ),            // Row
        ),              // Padding
      ],                // Stack.children
    ),                  // Stack
  ),                    // Container
),                      // GestureDetector
    );
  }
}

// ── Loading shimmer ───────────────────────────────────────────────────────────

class _DashboardLoading extends StatelessWidget {
  const _DashboardLoading();

  @override
  Widget build(BuildContext context) {
    return ListView(
      padding: const EdgeInsets.only(
        top: AppSpacing.md, left: AppSpacing.md,
        right: AppSpacing.md, bottom: 80,
      ),
      physics: const NeverScrollableScrollPhysics(),
      children: [
        // Stats grid shimmer
        GridView.count(
          crossAxisCount:   2,
          crossAxisSpacing: AppSpacing.sm,
          mainAxisSpacing:  AppSpacing.sm,
          childAspectRatio: 1.45,
          shrinkWrap:       true,
          physics:          const NeverScrollableScrollPhysics(),
          children: List.generate(
            4,
            (_) => _Shimmer(
              width:  double.infinity,
              height: double.infinity,
              radius: AppSpacing.radiusMd,
            ),
          ),
        ),
        const SizedBox(height: AppSpacing.lg),

        // Section header
        _Shimmer(width: 140, height: 12, radius: 6),
        const SizedBox(height: AppSpacing.sm),

        // Chart shimmer
        _Shimmer(width: double.infinity, height: 126, radius: AppSpacing.radiusMd),
        const SizedBox(height: AppSpacing.lg),

        // Section header
        _Shimmer(width: 120, height: 12, radius: 6),
        const SizedBox(height: AppSpacing.sm),

        // Event rows shimmer
        ...List.generate(
          5,
          (i) => Padding(
            padding: const EdgeInsets.only(bottom: AppSpacing.sm),
            child: _Shimmer(
              width:  double.infinity,
              height: 52,
              radius: AppSpacing.radiusSm,
            ),
          ),
        ),
      ],
    );
  }
}

// ── Error state ───────────────────────────────────────────────────────────────

class _DashboardError extends StatelessWidget {
  final String       message;
  final VoidCallback onRetry;
  const _DashboardError({required this.message, required this.onRetry});

  @override
  Widget build(BuildContext context) {
    final c = AppColors.of(context);
    return Center(
      child: Padding(
        padding: const EdgeInsets.all(AppSpacing.xl),
        child: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            Icon(Icons.cloud_off_outlined, size: 48, color: c.textSecondary),
            const SizedBox(height: AppSpacing.md),
            Text(
              'Erreur de chargement',
              style: TextStyle(
                fontSize:   16,
                fontWeight: FontWeight.w600,
                color:      c.textPrimary,
              ),
            ),
            const SizedBox(height: AppSpacing.sm),
            Text(
              message,
              textAlign: TextAlign.center,
              style: TextStyle(fontSize: 13, color: c.textSecondary),
            ),
            const SizedBox(height: AppSpacing.lg),
            TextButton.icon(
              onPressed: onRetry,
              icon:  const Icon(Icons.refresh),
              label: const Text('Réessayer'),
              style: TextButton.styleFrom(
                foregroundColor: c.primary,
              ),
            ),
          ],
        ),
      ),
    );
  }
}

// ── Shimmer box ───────────────────────────────────────────────────────────────

class _Shimmer extends StatefulWidget {
  final double width;
  final double height;
  final double radius;

  const _Shimmer({
    required this.width,
    required this.height,
    this.radius = 8,
  });

  @override
  State<_Shimmer> createState() => _ShimmerState();
}

class _ShimmerState extends State<_Shimmer>
    with SingleTickerProviderStateMixin {
  late final AnimationController _ctrl;
  late final Animation<double>   _anim;

  @override
  void initState() {
    super.initState();
    _ctrl = AnimationController(
      vsync:    this,
      duration: const Duration(milliseconds: 1200),
    )..repeat();
    _anim = Tween<double>(begin: -2.0, end: 2.0).animate(
      CurvedAnimation(parent: _ctrl, curve: Curves.easeInOut),
    );
  }

  @override
  void dispose() {
    _ctrl.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    final c = AppColors.of(context);
    return AnimatedBuilder(
      animation: _anim,
      builder: (_, __) {
        return Container(
          width:  widget.width,
          height: widget.height,
          decoration: BoxDecoration(
            borderRadius: BorderRadius.circular(widget.radius),
            gradient: LinearGradient(
              begin: Alignment(_anim.value - 1, 0),
              end:   Alignment(_anim.value + 1, 0),
              colors: [
                c.surfaceElevated,
                c.border,
                c.surfaceElevated,
              ],
              stops: const [0.0, 0.5, 1.0],
            ),
          ),
        );
      },
    );
  }
}
