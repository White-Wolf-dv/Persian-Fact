export class FactsProvider {
  /**
   * @param {Array<{id: number, topic: string, topic_fa: string, text: string}>} factsData
   */
  constructor(factsData) {
    this.facts = Array.isArray(factsData) ? factsData : [];
    this.seenIds = new Set();
  }

  /**
   * Returns a random fact without repeating until the pool is exhausted.
   * @param {string | null} [topic=null] Optional English or Persian topic name
   * @returns {{id: number, topic: string, topic_fa: string, text: string} | null}
   */
  getRandomFact(topic = null) {
    let pool = topic
      ? this.facts.filter(
          (f) =>
            f.topic.toLowerCase() === topic.toLowerCase() ||
            f.topic_fa === topic
        )
      : this.facts;

    if (pool.length === 0) return null;

    let unseen = pool.filter((f) => !this.seenIds.has(f.id));
    if (unseen.length === 0) {
      pool.forEach((f) => this.seenIds.delete(f.id));
      unseen = pool;
    }

    const picked = unseen[Math.floor(Math.random() * unseen.length)];
    this.seenIds.add(picked.id);
    return picked;
  }

  /**
   * Returns all unique topics available in the dataset.
   * @returns {Array<{en: string, fa: string}>}
   */
  getTopics() {
    const map = new Map();
    for (const f of this.facts) {
      if (!map.has(f.topic)) {
        map.set(f.topic, { en: f.topic, fa: f.topic_fa });
      }
    }
    return Array.from(map.values());
  }

  /**
   * Resets the seen facts history.
   */
  resetHistory() {
    this.seenIds.clear();
  }
}
