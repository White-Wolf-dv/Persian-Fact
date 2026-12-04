export interface Fact {
  id: number;
  topic: string;
  topic_fa: string;
  text: string;
}

export interface TopicInfo {
  en: string;
  fa: string;
}

export class FactsProvider {
  constructor(factsData: Fact[]);
  getRandomFact(topic?: string | null): Fact | null;
  getTopics(): TopicInfo[];
  resetHistory(): void;
}
