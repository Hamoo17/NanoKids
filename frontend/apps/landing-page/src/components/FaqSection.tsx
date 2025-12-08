import { getLandingContent } from '@/lib/api';
import {
  Accordion,
  AccordionContent,
  AccordionItem,
  AccordionTrigger,
} from '@/components/ui/accordion';

export async function FaqSection() {
  const content = await getLandingContent();
  const faqs = content?.faqs || [];

  if (faqs.length === 0) {
    return null;
  }

  return (
    <section id="faq" className="section-padding bg-white">
      <div className="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8">
        {/* Section Header */}
        <div className="text-center mb-16">
          <h2 className="text-4xl sm:text-5xl font-heading font-extrabold text-gray-800 mb-4">
            Frequently Asked Questions
          </h2>
          <p className="text-xl text-gray-600">
            Everything you need to know about NanoKids
          </p>
        </div>

        {/* FAQ Accordion */}
        <Accordion type="single" collapsible className="space-y-4">
          {faqs.map((faq: any, index: number) => (
            <AccordionItem
              key={faq.id}
              value={`item-${index}`}
              className="bg-gray-50 rounded-2xl border-2 border-transparent hover:border-blue-400 transition-colors px-6"
            >
              <AccordionTrigger className="text-left font-heading font-bold text-lg text-gray-800 py-6 hover:no-underline">
                {faq.question}
              </AccordionTrigger>
              <AccordionContent className="text-gray-600 leading-relaxed pb-6">
                {faq.answer}
              </AccordionContent>
            </AccordionItem>
          ))}
        </Accordion>
      </div>
    </section>
  );
}
