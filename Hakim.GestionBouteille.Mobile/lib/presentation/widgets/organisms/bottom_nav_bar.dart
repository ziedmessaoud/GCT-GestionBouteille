import 'package:flutter/material.dart';
import '../../../core/constants/app_colors.dart';

// ── Tab definition ────────────────────────────────────────────────────────────

@immutable
class _TabDef {
  final String   label;
  final IconData icon;
  final IconData activeIcon;

  const _TabDef({
    required this.label,
    required this.icon,
    required this.activeIcon,
  });
}

// ── Public widget ─────────────────────────────────────────────────────────────

/// Custom bottom navigation bar with a sliding pill indicator.
///
/// Tabs (index → route):
///   0  Dashboard  /dashboard
///   1  Terminaux  /events
///   2  Bouteilles /bottles
///   3  Rapports   /statistics
class BottomNavBar extends StatelessWidget {
  final int               currentIndex;
  final ValueChanged<int> onTap;

  const BottomNavBar({
    super.key,
    required this.currentIndex,
    required this.onTap,
  });

  static const _tabs = [
    _TabDef(
      label:      'Dashboard',
      icon:       Icons.dashboard_outlined,
      activeIcon: Icons.dashboard,
    ),
    _TabDef(
      label:      'Terminaux',
      icon:       Icons.router_outlined,
      activeIcon: Icons.router,
    ),
    _TabDef(
      label:      'Bouteilles',
      icon:       Icons.propane_tank_outlined,
      activeIcon: Icons.propane_tank,
    ),
    _TabDef(
      label:      'Rapports',
      icon:       Icons.bar_chart_outlined,
      activeIcon: Icons.bar_chart,
    ),
  ];

  @override
  Widget build(BuildContext context) {
    final c = AppColors.of(context);

    return Container(
      decoration: BoxDecoration(
        color:  Theme.of(context).colorScheme.surface,
        border: Border(top: BorderSide(color: c.border, width: 0.5)),
      ),
      child: SafeArea(
        top: false,
        child: SizedBox(
          height: 68,
          child: LayoutBuilder(
            builder: (context, constraints) {
              final totalWidth = constraints.maxWidth;
              final tabWidth   = totalWidth / _tabs.length;
              final pillWidth  = tabWidth * 0.64;
              final pillLeft   = currentIndex * tabWidth + (tabWidth - pillWidth) / 2;

              return Stack(
                children: [
                  // Sliding pill — follows the active tab
                  AnimatedPositioned(
                    duration: const Duration(milliseconds: 280),
                    curve:    Curves.easeInOut,
                    left:     pillLeft,
                    top:      10,
                    child:    Container(
                      width:  pillWidth,
                      height: 38,
                      decoration: BoxDecoration(
                        color:        c.primary.withOpacity(0.10),
                        borderRadius: BorderRadius.circular(20),
                      ),
                    ),
                  ),

                  // Tab items
                  Row(
                    children: List.generate(
                      _tabs.length,
                      (i) => Expanded(
                        child: _NavTab(
                          tab:      _tabs[i],
                          isActive: currentIndex == i,
                          onTap:    () => onTap(i),
                        ),
                      ),
                    ),
                  ),
                ],
              );
            },
          ),
        ),
      ),
    );
  }
}

// ── Single tab ────────────────────────────────────────────────────────────────

class _NavTab extends StatelessWidget {
  final _TabDef      tab;
  final bool         isActive;
  final VoidCallback onTap;

  const _NavTab({
    required this.tab,
    required this.isActive,
    required this.onTap,
  });

  @override
  Widget build(BuildContext context) {
    final c     = AppColors.of(context);
    final color = isActive ? c.primary : c.textSecondary;

    return GestureDetector(
      onTap:    onTap,
      behavior: HitTestBehavior.opaque,
      child: SizedBox(
        height: 68,
        child: Column(
          mainAxisAlignment: MainAxisAlignment.center,
          children: [
            // Icon — crossfade between outlined ↔ filled
            AnimatedSwitcher(
              duration:       const Duration(milliseconds: 200),
              switchInCurve:  Curves.easeIn,
              switchOutCurve: Curves.easeOut,
              transitionBuilder: (child, anim) =>
                  FadeTransition(opacity: anim, child: child),
              child: Icon(
                isActive ? tab.activeIcon : tab.icon,
                key:   ValueKey('${tab.label}_$isActive'),
                color: color,
                size:  22,
              ),
            ),
            const SizedBox(height: 3),

            // Label — animated color + weight
            AnimatedDefaultTextStyle(
              duration: const Duration(milliseconds: 200),
              curve:    Curves.easeInOut,
              style: TextStyle(
                fontSize:   10,
                fontWeight: isActive ? FontWeight.w600 : FontWeight.w400,
                color:      color,
                height:     1.2,
              ),
              child: Text(tab.label),
            ),
          ],
        ),
      ),
    );
  }
}
