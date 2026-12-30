"""Guardrails for the production-readiness runbook (issues #38 and #49)."""

from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]
RUNBOOK = ROOT / "docs" / "PRODUCTION-READINESS.md"


class ProductionReadinessTests(unittest.TestCase):
    def setUp(self):
        self.runbook = RUNBOOK.read_text(encoding="utf-8")

    def test_runbook_keeps_production_gate_closed(self):
        self.assertIn("not production-ready", self.runbook)
        self.assertIn("Do not remove the `[Authorize]` attributes", self.runbook)

    def test_runbook_stages_identity_and_host_decisions(self):
        self.assertIn("identity provider (owner choice required)", self.runbook)
        self.assertIn("target host rehearsal (issue #49)", self.runbook)
        self.assertIn("Application Insights telemetry", self.runbook)

    def test_readme_links_the_runbook(self):
        readme = (ROOT / "README.md").read_text(encoding="utf-8")
        self.assertIn("docs/PRODUCTION-READINESS.md", readme)


if __name__ == "__main__":
    unittest.main()
